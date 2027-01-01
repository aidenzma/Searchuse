using UnityEngine;

public class TerrainNN
{
    int[] layerSizes;
    public float[][] neurons;
    public float[][] biases;
    float[][] deltas; 
    public float[][][] weights;
    int[] outputGroupSizes;

    float[] probabilityLowers;
    float[] probabilityUppers;
    public int[] GetLS() {
        return (int[]) layerSizes.Clone();
    }
    public float[][] GetNeurons() {
        return (float[][]) neurons.Clone();
    }
    public float[][] GetBiases() {
        return (float[][]) biases.Clone();
    }
    public float[][] GetDeltas() {
        return (float[][]) deltas.Clone();
    }
    public float[][][] GetWeights() {
        return (float[][][]) weights.Clone();
    }
    public int[] GetOGS() {
        return (int[]) outputGroupSizes.Clone();
    }
    public void SetProbabilityBounds(float[] PL, float[] PU) {
        probabilityLowers = (float[]) PL.Clone();
        probabilityUppers = (float[]) PU.Clone();
    }
    public TerrainNN(int[] sizes, int[] groupSizes, bool setWeights, float[] PL, float[] PU) {
        probabilityLowers = (float[]) PL.Clone();
        probabilityUppers = (float[]) PU.Clone();
        layerSizes = (int[]) sizes.Clone();
        outputGroupSizes = (int[]) groupSizes.Clone();
        neurons = new float[layerSizes.Length][];
        for (int i = 0; i < layerSizes.Length; i++) {
            neurons[i] = new float[layerSizes[i]];
        }
        biases = new float[layerSizes.Length][];
        for (int i = 1; i < layerSizes.Length; i++) {
            biases[i] = new float[layerSizes[i]];
        }
        deltas = new float[layerSizes.Length][];
        for (int i = 1; i < layerSizes.Length; i++) {
            deltas[i] = new float[layerSizes[i]];
        }
        weights = new float[layerSizes.Length][][];
        for (int i = 1; i < layerSizes.Length; i++) {
            float r = 0;
            if (i == layerSizes.Length - 1) {
                r = Mathf.Sqrt(3f / layerSizes[i - 1]);
            } else {
                r = Mathf.Sqrt(6f / layerSizes[i - 1]);
            }
            weights[i] = new float[layerSizes[i]][];
            for (int j = 0; j < weights[i].Length; j++) {
                weights[i][j] = new float[layerSizes[i - 1]];
                if (setWeights) {
                    for (int k = 0; k < weights[i][j].Length; k++) {
                        weights[i][j][k] = UnityEngine.Random.Range(-r, r);
                    }
                }
            }
        }
    }

    public float[] ForwardPropagate(float[] inputs) {
        neurons[0] = (float[]) inputs.Clone();
        for (int i = 1; i < neurons.Length; i++) {
            for (int j = 0; j < neurons[i].Length; j++) {
                float sum = biases[i][j];
                for (int k = 0; k < neurons[i - 1].Length; k++) {
                    sum += neurons[i - 1][k] * weights[i][j][k];
                }
                if (i == neurons.Length - 1) {
                    neurons[i][j] = sum;
                } else {
                    neurons[i][j] = ReLU(sum);
                }
            }
        }
        float[] output = new float[neurons[neurons.Length - 1].Length];
        int index = 0;
        for (int i = 0; i < outputGroupSizes.Length; i++) {
            float[] outputGroup = new float[outputGroupSizes[i]];
            for (int j = 0; j < outputGroupSizes[i]; j++) {
                outputGroup[j] = neurons[neurons.Length - 1][index];
                index++;
            }
            float[] SM = Softmax(outputGroup);
            for (int j = 0; j < outputGroupSizes[i]; j++) {
                output[index - outputGroupSizes[i] + j] = SM[j];
            }
        }
        neurons[neurons.Length - 1] = (float[]) output.Clone();
        return output;
    }
    float ReLU(float f) {
        return Mathf.Max(0, f);
    }
    float[] Softmax(float[] logits) {
        float max = logits[0];
        for (int i = 1; i < logits.Length; i++) {
            if (logits[i] > max) {
                max = logits[i];
            }
        }
        float[] retList = new float[logits.Length];
        float sum = 0;
        for (int i = 0; i < logits.Length; i++) {
            retList[i] = Mathf.Exp(logits[i] - max);
            sum += retList[i];
        }
        
        for (int i = 0; i < retList.Length; i++) {
            retList[i] /= sum;
        }
        return retList;
    }
    public void BackPropagate(float[] targets, float learningRate, int mode) { //mode == 1: train weights and biases mode == 2: train inputs
        float[] outputs = neurons[neurons.Length - 1];
        int outputLength = outputs.Length;
        for (int i = 0; i < outputLength; i++) {
            deltas[neurons.Length - 1][i] = outputs[i] - targets[i]; //2f * (outputs[i] - targets[i]) / outputLength;
        }
        for (int i = neurons.Length - 2; i >= 1; i--) {
            for (int j = 0; j < deltas[i].Length; j++) {
                if (neurons[i][j] == 0) {
                    deltas[i][j] = 0;
                } else if (neurons[i][j] > 0) {
                    float sum = 0;
                    for (int k = 0; k < deltas[i + 1].Length; k++) {
                        sum += deltas[i + 1][k] * weights[i + 1][k][j];
                    }
                    deltas[i][j] = sum;
                }
            }
        }
        if (mode == 1) {
            for (int i = 1; i < deltas.Length; i++) {
                for (int j = 0; j < biases[i].Length; j++) {
                    biases[i][j] -= learningRate * deltas[i][j];
                }
                for (int j = 0; j < weights[i].Length; j++) {
                    for (int k = 0; k < weights[i][j].Length; k++) {
                        weights[i][j][k] -= learningRate * deltas[i][j] * neurons[i - 1][k];
                    }
                }
            }
        } else if (mode == 2) {
            for (int i = 0; i < neurons[0].Length; i++) {
                float sum = 0;
                for (int j = 0; j < deltas[1].Length; j++) {
                    sum += deltas[1][j] * weights[1][j][i];
                }
                neurons[0][i] = Mathf.Clamp(neurons[0][i] - learningRate * sum, probabilityLowers[i], probabilityUppers[i]);
            }
        }
    }
}
