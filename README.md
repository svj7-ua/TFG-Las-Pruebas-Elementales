# Trials of Elements (Las Pruebas Elementales)

A fast-paced 3D roguelite with 2D pixel-art characters, made in Unity. You play a mage who fights through procedurally generated dungeons, chaining spell cards and collecting runes to beat the boss at the end of each level.

I designed and programmed it on my own as my Final Degree Project in Computer Engineering at the University of Alicante (2025).

**[Play it on itch.io](https://nombredeejemplo-dev.itch.io/trials-of-elements-tfg)** · **[Watch the gameplay video](https://www.youtube.com/watch?v=PX2SuJatWmQ)** · **[Read the thesis (Spanish)](https://rua.ua.es/entities/publication/e51bec60-823e-461a-8260-665a12a478a0)**

![A fight against a golem, slimes and a magician, with several spell cards chaining at once](docs/images/combat-room.png)

## What I built

- **Code:** about 14,600 lines of C#, covering dungeon generation, combat, enemy AI, inventory and saving. The base of the dungeon generator is adapted from an open-source project, credited below.
- **Game design:** the combat, the synergy system and the full Game Design Document, which is part of the thesis.
- **Pixel art:** the player character, its attacks, the spell cards, the runes and the interface, more than 200 sprites drawn in Aseprite.

The 3D models, most enemy sprites, the visual effects and the audio come from other artists. They are credited in [THIRD_PARTY_ASSETS.md](THIRD_PARTY_ASSETS.md).

## Technical highlights

### Procedural dungeons

Every level is generated at runtime, and each new level adds rooms. [`RoomsGenerator.cs`](TFG/Assets/Scripts/Dungeon_generation_Scripts/RoomsGenerator.cs) runs these steps:

1. Place the start room and the other rooms on a grid without overlaps.
2. Connect them with a **Delaunay triangulation** ([`Delaunay.cs`](TFG/Assets/Scripts/Delaunay.cs)).
3. Reduce the graph to a minimum spanning tree with **Prim's algorithm** ([`Prim.cs`](TFG/Assets/Scripts/Prim.cs)), so every room is reachable. Then add back some random edges to create loops.
4. Turn dead ends into the boss room and the reward rooms.
5. Carve the hallways with **A\***. Existing hallways cost less, so paths tend to merge.
6. Pick a room prefab that fits the doors each room needs, then bake the NavMesh for the enemies.

The triangulation, graph and grid classes are adapted from [DungeonGenerator](https://github.com/vazgriz/DungeonGenerator) by Ryan Vazquez (MIT). On top of it I added the room roles, door-aware prefabs, protected dead ends, level growth and the minimap.

| Delaunay triangulation | Generated layout | Final dungeon |
|:---:|:---:|:---:|
| <img src="docs/images/delaunay.png" alt="Rooms joined by the edges of a Delaunay triangulation" width="270"> | <img src="docs/images/level-generated.png" alt="Top view of a level with its room graph drawn over it" width="270"> | <img src="docs/images/dungeon.png" alt="A finished dungeon seen from above" width="270"> |

### Spell cards that chain

The player has three attacks: melee, ranged and dash. Each one holds an ordered list of spell cards. The first card triggers on hit, and what it hits triggers the next card, so the same cards in a different order give a different result.

Every card implements [`IEffect`](TFG/Assets/Scripts/Player/IEffect.cs) and is created by a [factory](TFG/Assets/Scripts/Player/SpellCards/SpellCard_Factory.cs). Each hitbox knows its position in the list, which is how the chain moves forward.

| <img src="docs/images/cards/convoke-lightning.png" alt="" width="64"> | <img src="docs/images/cards/electric-explosion.png" alt="" width="64"> | <img src="docs/images/cards/fire-explosion.png" alt="" width="64"> | <img src="docs/images/cards/wildfire.png" alt="" width="64"> | <img src="docs/images/cards/poison-puddle.png" alt="" width="64"> | <img src="docs/images/cards/meteor-rain.png" alt="" width="64"> | <img src="docs/images/cards/healing-area.png" alt="" width="64"> | <img src="docs/images/cards/wind-shield.png" alt="" width="64"> |
|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| Convoke Lightning | Electric Explosion | Fire Explosion | Wildfire | Poison Puddle | Meteor Rain | Healing Area | Wind Shield |

### Runes that fuse

There are 34 passive runes behind a common [`IItem`](TFG/Assets/Scripts/Player/Items/IItem.cs) interface. Seven of them can only be obtained by fusing two others during a run.

| Rune | Effect |
|---|---|
| <img src="docs/images/runes/orb.png" alt="" width="40"> Elemental Orb | An orb of one element circles the player |
| <img src="docs/images/runes/slash.png" alt="" width="40"> Elemental Slash | Attacks have a chance to create an extra elemental slash |
| <img src="docs/images/runes/adept.png" alt="" width="40"> Elemental Adept | Ignores enemy resistance to one element |
| <img src="docs/images/runes/master-adept.png" alt="" width="40"> Master Adept (fusion) | Two equal Adept runes: also ignores immunity |
| <img src="docs/images/runes/glass-cannon.png" alt="" width="40"> Glass Cannon | Deal and receive 100% more damage |
| <img src="docs/images/runes/soul-vampirism.png" alt="" width="40"> Soul Vampirism (fusion) | Soul Eater plus Vampirism: also heals 5 health per kill |

### Enemies and bosses

- **Regular enemies:** four elemental slimes, a golem and a magician.
- **Bosses:** the Grafted Widow, the Ancient Golem, and the twin Lords of Fire and Poison, who fight together.
- **AI:** each boss implements [`IBossBehaviours`](TFG/Assets/Scripts/Enemies/EnemiesBehaviour/IBossBehaviours.cs) on top of a shared [state-based controller](TFG/Assets/Scripts/Enemies/EnemiesBehaviour/BossGeneralBehaviour.cs).
- **Damage:** a [hitbox](TFG/Assets/Scripts/Hitbox.cs) and [hurtbox](TFG/Assets/Scripts/Hurtbox.cs) model handles five elements, resistances, immunities and status effects such as poison, burning and slow.

| Grafted Widow | Ancient Golem |
|:---:|:---:|
| <img src="docs/images/combat-boss-widow.png" alt="The player fighting the Grafted Widow" width="400"> | <img src="docs/images/combat-boss-golem.png" alt="The Ancient Golem firing a large beam at the player" width="400"> |

### Saving and settings

After the thesis I rewrote the save system, which used `BinaryFormatter` and only saved when quitting from the menu.

- **Autosave:** [`SaveSystem`](TFG/Assets/Scripts/Data/SaveSystem.cs) saves after each purchase, equipment change and finished run, and when the game closes.
- **Readable format:** progress is stored as versioned JSON. [`SaveFile`](TFG/Assets/Scripts/Data/SaveFile.cs) stores unlocks by name instead of by position, so adding new runes or cards doesn't mix up old saves.
- **Safe writes:** each save goes to a temporary file first and then replaces the old one, which is kept as a backup.
- **Recovery:** if the save is damaged, the game loads the backup. The damaged file is renamed, never deleted.
- **Old saves:** progress from the previous binary format is [imported automatically](TFG/Assets/Scripts/Data/LegacySaveImporter.cs).

The settings menu controls the display, resolution, full screen and volume. [`GameSettings`](TFG/Assets/Scripts/Data/GameSettings.cs) keeps them in `PlayerPrefs`, separate from the player's progress.

<p align="center"><img src="docs/images/settings.png" alt="The settings menu with display, resolution, full screen and audio options" width="500"></p>

### Pixel art

The player has idle, run and attack animations in four directions, at 64×64 pixels per frame.

| Idle | Run | Attack | Third fire attack |
|:---:|:---:|:---:|:---:|
| <img src="docs/images/player/idle.png" alt="Idle sprite sheet"> | <img src="docs/images/player/run.png" alt="Run sprite sheet"> | <img src="docs/images/player/attack.png" alt="Attack sprite sheet"> | <img src="docs/images/player/fire-attack.png" alt="Fire attack sprite sheet"> |

## More screenshots

| Lobby, where gems unlock new cards and runes | Inventory, where the card order is set |
|:---:|:---:|
| <img src="docs/images/lobby.png" alt="The lobby with two vendors and the summoning circle" width="400"> | <img src="docs/images/inventory.png" alt="The inventory with runes on the left and three rows of spell cards" width="400"> |

![The interface during a run: health, gems, attack cooldowns and minimap](docs/images/hud.png)

## Controls

| Input | Action |
|---|---|
| `W` `A` `S` `D` | Move |
| Mouse | Aim |
| Left click | Melee attack |
| Right click | Ranged attack |
| `Space` | Dash |
| `E` | Interact |
| `Tab` | Inventory |
| `Esc` | Pause menu |

## Opening the project

To play, use the [itch.io build](https://nombredeejemplo-dev.itch.io/trials-of-elements-tfg).

To browse the project, open the `TFG` folder with **Unity 2022.3.36f1** (Universal Render Pipeline) and start from `Assets/Scenes/MainMenu.unity`.

**The repository does not run as is.** Paid and restricted third-party assets are left out, so some enemies, effects and sounds will be missing. [THIRD_PARTY_ASSETS.md](THIRD_PARTY_ASSETS.md) lists what is missing and where it goes.

| Folder in `TFG/Assets` | Contents |
|---|---|
| `Scripts/Dungeon_generation_Scripts`, `Namespaces` | Level generation, graph and A\* types |
| `Scripts/Player` | Player, inventory, spell cards, runes and shops |
| `Scripts/Enemies` | Enemy and boss behaviour |
| `Scripts/Data` | Save system and settings |
| `Scenes` | Main menu, lobby and game |

## What comes next

- A playable tutorial
- More enemies, spell cards and runes
- Better feedback when the player is hit
- Object pooling, to avoid frame drops when many attacks spawn at once
- A clearer minimap
- Key rebinding

## License

[PolyForm Strict 1.0.0](LICENSE). You can read the code and use the game for non-commercial purposes, but you can't redistribute it, modify it or build on it. This is not an open source license.

It covers only my own work. Third-party code and assets keep their own licenses, listed in [THIRD_PARTY_ASSETS.md](THIRD_PARTY_ASSETS.md). The thesis (`rua.pdf`) is published under CC BY-NC-ND.

## Author

Santiago Vila Juan · [GitHub](https://github.com/svj7-ua)

Thesis supervisor: Diego Viejo Hernando
