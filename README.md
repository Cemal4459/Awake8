# Wake Me When She's Gone

**Entertech & Kent SpringJam '26** · 2D puzzle platformer · Unity 6000.3.10f1 · C#

[Play on Windows](https://cemalyldz.itch.io/wake-me)

Explore a moonlit graveyard where keys and switches change the paths you can take. A gate might need several keys, and the last key you picked up matters.

![A ghost and a key in the moonlit graveyard](docs/gameplay.jpg)

## My contribution

I helped shape the puzzles, built the Unity project and programmed the inventory, gates and switches.

## Follow a key through the code

| Script | Responsibility |
| --- | --- |
| [Star](Assets/Cemal/Scripts/Star.cs) and [StarColor](Assets/Cemal/Scripts/StarColor.cs) | Define a key's type and inventory icon. The project calls keys stars internally. |
| [PlayerInventory](Assets/Cemal/Scripts/PlayerInventory.cs) | Tracks carried items, exposes the most recently collected one and updates the UI. |
| [DoorSocket](Assets/Cemal/Scripts/DoorSocket.cs) | Checks the key type, counts inserted keys and changes the sprite and collider when the gate opens. |

## Test case

Set a door's required key count to two. Call `Interact` with a player inventory holding a mismatched key. The door should stay closed and the player should keep the key. Insert one matching key and check that the collider still blocks passage. With the second matching key, the collider becomes a trigger.

## Controls

| Input | Action |
| --- | --- |
| A / D | Move |
| Space | Jump |
| E / Q | Pick up / drop a key |
| F | Interact |

## Run the Unity project

1. Clone this repository and open the folder containing `Assets`, `Packages` and `ProjectSettings` in Unity Hub.
2. Use **Unity 6000.3.10f1** and wait for the packages to load.
3. Open [MainMenu](Assets/Cemal/Scenes/MainMenu.unity) and press Play.

Start with [Awake1](Assets/Cemal/Scenes/Awake1.unity) to inspect the first level.
