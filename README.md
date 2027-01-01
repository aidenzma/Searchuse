# Searchuse
A turn-based multiplayer strategy game where you search for and use various items-- two words, endless possibilities.

<img width="426" height="240" alt="showcaseGif" src="https://github.com/user-attachments/assets/94bff7f7-ccc9-40c0-acdd-65a3b8586470" />

[Watch the full trailer!](https://youtu.be/wL6j5aslFXA?si=kqHv4Ss_ghTPof_v)

Try here:

https://ai-zamden.itch.io/searchuse

**To launch:**

**Browser:**
-   Find the itch.io page (demo)
-   Press "Run game"

**Download zip:**
-   Press download
-   In files, locate the zip, right click, and press extract all
-   Find the folder you extracted to

    **Windows:**
-     Double-click "Searchuse 2.exe"

  **Linux:**
-     Right-click "Searchuse Linux.x86_64" and select Properties
-     Go to the Permissions tab and check the box for "Allow executing file as program"/"Is executable"
-     Double-click "Searchuse Linux.x86_64"

Play bot or play a friend using the join code

What Searchuse is all about
- Move, Search and Use
- Try to locate and attack the enemy before he does it to you
- Intel is key
- Use strategic thinking to create plans
- Use logical deduction/reasoning to infer deeper layers of information about the enemy
- Don't step on landmines!!

Controls:
- Arrow keys to move
- R to replay enemy action
- I to open inventory
- C to open items on cooldown
- B to open book inventory
- S to open stats book
- L to open terrain drop chances
- T to see how many turns it's been
- V to change the volume
- Space to skip searching animation
- If the screen is stuck in fullscreen press alt + shift + enter to exit

Credits:
- Some sound effects are from games such as Minecraft, CS2, Last Day on Earth, and other games.
- Some items, such as Invis Pot, AWP, and Bandages, were inspired by the games mentioned above.
- The Invis Pot artwork was redrawn by me using Minecraft's invisibility potion as a reference, including its colors.
- I learned the Unity interface using [this YouTube tutorial series](https://youtu.be/HwI90YLqMaY?si=SB3Whnh2m-d1OLkO).

AI Assistance:

I used Google Gemini throughout development, primarily to learn the syntax and concepts behind C#.

- General programming: Used Gemini for lower-level tasks, such as positioning objects in the game.
- Multiplayer networking: Used Gemini to help me configure the online relay system. I tested generated code, reported errors, and iterated on the results. (See [RelayScript.cs](Assets/Scripts/RelayScript.cs))
- Neural-network AI: Gemini generated the initial neural network implementation, which I subsequently modified to fit the game, incorporating game-specific info like airdrop locations, inferred enemy states, and other mechanics. (See [BotBrain.cs](Assets/Scripts/BotBrain.cs))
- Build process: Used Gemini extensively to configure builds for Linux and Web.
- Original work: Most of the code and all of the art assets were created by me.

Code Highlights:

For anyone interested in the technical implementation, here are some of the most interesting parts of Searchuse's codebase.

- Main script: [LocalScript.cs](Assets/Scripts/LocalScript.cs) - The main script handling much of the game's core mechanics, including the grid-based vision system ([lines 8155-8925](Assets/Scripts/LocalScript.cs#L8155-L8925)).
- Hardcoded bot logic: [BotScript.cs](Assets/Scripts/BotScript.cs) - Contains the decision-making logic of the hardcoded bot.
- Neural-network bot logic: [BotBrain.cs](Assets/Scripts/BotBrain.cs) - Contains the decision-making logic of the neural-network bot.


While the Scripts folder is located within Assets, I've placed a copy in the repository's root directory for easier access.
