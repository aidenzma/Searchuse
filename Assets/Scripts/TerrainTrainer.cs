using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class TerrainTrainer : MonoBehaviour
{
    TerrainNN nn;
    [SerializeField] LocalScript localScript;
    void Start()
    {
        /*nn = new TerrainNN(new int[] {2, 16, 16, 5}, new int[] {3, 2});
        float aLoss = 0;
        for (int i = 1; i <= 100000; i++) {
            float x1 = UnityEngine.Random.Range(0f, 1f);
            float x2 = UnityEngine.Random.Range(0f, 1f);
            float[] y = new float[] {x1 * x2, x1 * (1 - x2), 1 - x1, x2 * x2, 1 - x2 * x2};
            float[] predictions = nn.ForwardPropagate(new float[] {x1, x2});
            nn.BackPropagate(y, 0.01f);
            float lossSum = 0;
            for (int j = 0; j < y.Length; j++) {
                lossSum += -y[j] * Mathf.Log(Mathf.Max(predictions[j], 1e-10f));
            } 
            float minLoss = 0;
            for (int j = 0; j < y.Length; j++) {
                minLoss += -y[j] * Mathf.Log(Mathf.Max(y[j], 1e-10f));
            } 
            aLoss += lossSum - minLoss; //(Mathf.Pow((predictions[0] - y1), 2) + Mathf.Pow((predictions[1] - y2), 2)) / 2;
            if (i == 1) {
                Debug.Log("Initial KL divergence = " + aLoss);
            }
            if (i % 10000 == 0) {
                Debug.Log("Average KL divergence when i = " + i + "= " + aLoss / 10000f);
                aLoss = 0;
            }
        }
        for (int i = 0; i < 20; i++) {
            float x1 = UnityEngine.Random.Range(0f, 1f);
            float x2 = UnityEngine.Random.Range(0f, 1f);
            float[] y = new float[] {x1 * x2, x1 * (1 - x2), 1 - x1, x2 * x2, 1 - x2 * x2};
            float[] predictions = nn.ForwardPropagate(new float[] {x1, x2});
            
            Debug.Log("x1 = " + x1 + ", x2 = " + x2
                + " | Predicted y1 = " + predictions[0]
                + ", Actual y1 = " + y[0]
                + " | Predicted y2 = " + predictions[1]
                + ", Actual y2 = " + y[1]
                + " | Predicted y3 = " + predictions[2]
                + ", Actual y3 = " + y[2]
                + " | Predicted y4 = " + predictions[3]
                + ", Actual y4 = " + y[3]
                + " | Predicted y5 = " + predictions[4]
                + ", Actual y5 = " + y[4]);
        }*/
        
    }

    public void Train(bool retrain, bool newFlashcards, bool trainFurther, bool findFinalKL, bool doTest) {
        //bool retrain = false;
        string modelPath = Path.Combine(Application.persistentDataPath, "terrainModel.json");
        if (retrain || !File.Exists(modelPath)) {
            nn = new TerrainNN(new int[] {15, 64, 64, 32, 86}, new int[] {22, 12, 52}, true, localScript.GPLowers.ToArray(), localScript.GPUppers.ToArray());
            Debug.Log("New model created");
        } else {
            LoadModel(modelPath);
            Debug.Log("Existing terrain model loaded!");
            nn.SetProbabilityBounds(localScript.GPLowers.ToArray(), localScript.GPUppers.ToArray());
        }
        
        List<float[]> trainingInputs = new List<float[]>();
        List<float[]> trainingTargets = new List<float[]>();
        //bool newFlashcards = false;
        string path = Path.Combine(Application.persistentDataPath, "terrainTrainingDataset10k.json");
        if (newFlashcards || !File.Exists(path)) {
            var timer = System.Diagnostics.Stopwatch.StartNew();
            Dataset data = new Dataset();
            for (int i = 0; i < 10000; i++) {
                List<float> randomGP = localScript.GetRandomGP();
                //var timer2 = System.Diagnostics.Stopwatch.StartNew();
                //Debug.Log("Set " + i + " | Parameters: " + string.Join(", ", randomGP));
                float[][] GMD = localScript.GenerateMapDistribution(randomGP);
                //timer2.Stop();
                //Debug.Log("Set " + i + ": " + timer2.Elapsed.TotalSeconds + "s | Parameters: " + string.Join(", ", randomGP));
                float[] targets = GMD.SelectMany(x => x).ToArray();
                trainingInputs.Add(randomGP.ToArray());
                trainingTargets.Add(targets);
                data.flashcards.Add(new Flashcard {inputs = randomGP.ToArray(), targets = targets});
            }
            string json = JsonUtility.ToJson(data, true);
            
            File.WriteAllText(path, json);
            timer.Stop();
            Debug.Log("Flashcard generation time: " + timer.Elapsed.TotalSeconds);
        } else {
            string json = File.ReadAllText(path);
            Dataset data = JsonUtility.FromJson<Dataset>(json);
            foreach (Flashcard f in data.flashcards) {
                trainingInputs.Add(f.inputs);
                trainingTargets.Add(f.targets);
            }
        }
        Debug.Log("Dataset path: " + path);
        Debug.Log("Flashcards loaded: " + trainingInputs.Count);
        //bool trainFurther = false;
        if (trainFurther) {
            float aLoss = 0;
            for (int i = 1; i <= 100000; i++) {
                int index = UnityEngine.Random.Range(0, trainingInputs.Count);
                float[] predictions = nn.ForwardPropagate(trainingInputs[index]);
                aLoss += KLDivergence(trainingTargets[index], predictions);
                nn.BackPropagate(trainingTargets[index], 0.01f, 1);
                if (i % 1000 == 0) {
                    Debug.Log("Average KL divergence when i = " + i + "= " + aLoss / 1000f);
                    aLoss = 0;
                }
            }
            SaveModel(modelPath);
        }
        if (findFinalKL) {
            float finalLoss = 0;
            for (int i = 0; i < trainingInputs.Count; i++) {
                float[] predictions = nn.ForwardPropagate(trainingInputs[i]);
                finalLoss += KLDivergence(trainingTargets[i], predictions);
            }
            Debug.Log("Final training KL = " + finalLoss / trainingInputs.Count);
        }
        if (doTest) {
            List<float> testKLs = new List<float>();
            float testLoss = 0;
            for (int i = 0; i < 100; i++) {
                List<float> randomGP = localScript.GetRandomGP();
                float[][] GMD = localScript.GenerateMapDistribution(randomGP);
                float[] predictions = nn.ForwardPropagate(randomGP.ToArray());
                int[] OGS = nn.GetOGS();
                int index = 0;
                //Debug.Log("Terrain test " + (i + 1) + ":");
                //Debug.Log("Parameters: " + string.Join(", ", randomGP));
                for (int j = 0; j < OGS.Length; j++) {
                    for (int k = 0; k < OGS[j]; k++) {
                        Debug.Log("index = " + index + ", actual bar = " + GMD[j][k] + ", predicted bar = " + predictions[index]);
                        index++;
                    }
                }
                float KL = KLDivergence(GMD.SelectMany(x => x).ToArray(), predictions);
                testLoss += KL;
                testKLs.Add(KL);
                Debug.Log("Test KL = " + KL);
            }
            testKLs.Sort();
            int n = testKLs.Count;

            float medianKL = n % 2 == 0
                ? (testKLs[n / 2 - 1] + testKLs[n / 2]) / 2f
                : testKLs[n / 2];
            Debug.Log("Average KL = " + testKLs.Average());
            Debug.Log("Minimum KL = " + testKLs.Min());
            Debug.Log("Maximum KL = " + testKLs.Max());
            Debug.Log("Median KL = " + medianKL);
            Debug.Log("Percentage below 0.05 = " +
                100f * testKLs.Count(x => x < 0.05f) / n + "%");
        }
    }
    public float[] Deploy(List<float> startingParameters, float[][] targets) {
        float[] parameters = (float[]) startingParameters.ToArray().Clone();
        parameters[11] = parameters[8];  // Mountain 5 = Mountain 2
        parameters[12] = parameters[10]; // Mountain 6 = Mountain 4
        parameters[13] = parameters[8];  // Mountain 7 = Mountain 2
        parameters[14] = parameters[10]; // Mountain 8 = Mountain 4
        float[] predictions = nn.ForwardPropagate(parameters);
        
        float KL = KLDivergence(targets.SelectMany(x => x).ToArray(), predictions);
        int iterations = 0;
        Debug.Log("Initial KL = " + KL);
        while (KL > 0.05f && iterations < 100000) {
            nn.BackPropagate(targets.SelectMany(x => x).ToArray(), 0.0001f, 2);
            nn.neurons[0][11] = nn.neurons[0][8];  // Mountain 5 = Mountain 2
            nn.neurons[0][12] = nn.neurons[0][10]; // Mountain 6 = Mountain 4
            nn.neurons[0][13] = nn.neurons[0][8];  // Mountain 7 = Mountain 2
            nn.neurons[0][14] = nn.neurons[0][10]; // Mountain 8 = Mountain 4
            predictions = nn.ForwardPropagate(nn.neurons[0]);
            
            KL = KLDivergence(targets.SelectMany(x => x).ToArray(), predictions);
            iterations++;
            if (iterations % 10000 == 0) {
                Debug.Log("Iteration " + iterations + ": KL = " + KL);
            }
        }
        Debug.Log("Final KL = " + KL);
        Debug.Log("Parameters: " + string.Join("f, ", nn.neurons[0]));
        float[] GMD = localScript.GenerateMapDistribution(nn.neurons[0].ToList()).SelectMany(x => x).ToArray();
        predictions = nn.ForwardPropagate(nn.neurons[0]);
        float[] flatTargets = targets.SelectMany(x => x).ToArray();
        for (int i = 0; i < GMD.Length; i++) {
            Debug.Log("i = " + i + " | Actual: " + GMD[i] + ", predicted: " + predictions[i] + ", desired: " + flatTargets[i]);
        }
        Debug.Log("Predicted vs desired KL = " + KLDivergence(flatTargets, predictions));
        Debug.Log("Actual vs desired KL = " + KLDivergence(flatTargets, GMD));
        Debug.Log("Actual vs predicted KL = " + KLDivergence(GMD, predictions));
        return (float[]) nn.neurons[0].Clone();
    }
    float KLDivergence(float[] targets, float[] predictions) {
        float sum = 0;
        for (int i = 0; i < targets.Length; i++) {
            if (targets[i] > 0) {
                sum += targets[i] * Mathf.Log(targets[i] / Mathf.Max(predictions[i], 1e-10f));
            }
        }
        return sum;
    }
    public void SaveModel(string path) {
        List<float> flatWeights = new List<float>();
        List<float> flatBiases = new List<float>();
        int[] LS = nn.GetLS();
        float[][] b = nn.GetBiases();
        float[][][] w = nn.GetWeights();
        int[] OGS = nn.GetOGS();
        for (int i = 1; i < LS.Length; i++) {
            for (int j = 0; j < LS[i]; j++) {
                for (int k = 0; k < LS[i - 1]; k++) {
                    flatWeights.Add(w[i][j][k]);
                }
                flatBiases.Add(b[i][j]);
            }
        }
        ModelData data = new ModelData {layerSizes = LS, outputGroups = OGS, weights = flatWeights.ToArray(), biases = flatBiases.ToArray()};
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }
    public void LoadModel(string path) {
        string json = File.ReadAllText(path);
        ModelData data = JsonUtility.FromJson<ModelData>(json);

        
        int[] LS = data.layerSizes;
        int[] OGS = data.outputGroups;
        float[] flatWeights = data.weights;
        float[] flatBiases = data.biases;

        nn = new TerrainNN(LS, OGS, false, localScript.GPLowers.ToArray(), localScript.GPUppers.ToArray());
        int wIndex = 0;
        int bIndex = 0;
        for (int i = 1; i < LS.Length; i++) {
            for (int j = 0; j < LS[i]; j++) {
                for (int k = 0; k < LS[i - 1]; k++) {
                    nn.weights[i][j][k] = flatWeights[wIndex];
                    wIndex++;
                }
                nn.biases[i][j] = flatBiases[bIndex];
                bIndex++;
            }
        }
    }
}

[System.Serializable]
public class Flashcard {
    public float[] inputs;
    public float[] targets;
}

[System.Serializable]
public class Dataset {
    public List<Flashcard> flashcards = new List<Flashcard>();
}

[System.Serializable]
public class ModelData {
    public int[] layerSizes;
    public int[] outputGroups;
    public float[] weights;
    public float[] biases;

}