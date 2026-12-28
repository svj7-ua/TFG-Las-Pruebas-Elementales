# Third-party assets and code

This game uses work by other artists. The [project license](LICENSE) does not cover any of it. Licenses were last checked on 2026-12-28 on each author's page.

## Included in this repository

| Asset | Author | License | Location in `TFG/Assets` |
|---|---|---|---|
| [KayKit Dungeon Pack](https://kaylousberg.itch.io/kaykit-dungeon-pack) (formerly Dungeon Remastered) | Kay Lousberg | [CC0](https://creativecommons.org/publicdomain/zero/1.0/) | `Assets/3D_Assets` |
| [Magic Summons](https://srzolda.itch.io/magic-summons) | SrZolda | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | `Assets/2D_Assets/SummonCircles`. Some sheets were padded, resized or given a new background |
| [Music_Pack_01](https://draelent.itch.io/free-music-pack-01), track "Jazz chill" | Draelent | CC BY | `Music/[Loop]_Jazz_chill.ogg` |
| TextMesh Pro resources and examples | Unity Technologies | Unity terms | `TextMesh Pro` |

## Not included

These files are listed in `.gitignore`. The game uses them, but their terms forbid sharing the files or do not clearly allow it.

| Asset | Author | Why it is left out | Location in `TFG/Assets` |
|---|---|---|---|
| [The DARK Series](https://penusbmic.itch.io) (bosses, magician, vendors) | Penusbmic | Paid. Reselling is forbidden and sharing the files is not addressed | `Assets/2D_Assets/Enemies`, `Assets/2D_Assets/NPCs` |
| [Golems Asset Pack](https://monopixelart.itch.io/golems-pack) | MonoPixelArt | Redistribution is forbidden | `Resources/Prefabs/Enemies/Golem` |
| [VFX packs and course files](https://www.gabrielaguiarprod.com), plus the effects adapted from them | Gabriel Aguiar Prod. | No public license found that allows sharing | `Assets/VFX`, `Assets/Shaders`, `vfx_*` prefabs, and the attack prefabs under `Resources/Prefabs` |
| [Retro RPG 50 Battle Magic SFX](https://leohpaz.itch.io/50-rpg-battle-magic-sfx) | Leohpaz | Paid. Redistribution is forbidden, even for free | `Music/Efectos` |
| [Roguelike Game Music: Stylized Levels](https://intersonic-sound.itch.io/roguelike-game-music-stylized-levels) | Intersonic Sound | Licensed for use in games. Sharing the files is not addressed | `Music/Falcon`, `Lord Of Clouds`, `Neurocandy`, `Nowhere`, `Sectors` |
| Slime sprites, animation templates, skybox and early placeholders | Source not recorded | License unknown | `Assets/2D_Assets/Enemies/Slime`, `Plantillas`, `Skybox`, `Fireball_Placeholder`, `Sample_Character.png`, and `Assets/UI/Loading.png` (a copy of the skybox) |

The `.meta` files stay in the repository. They contain no artwork, only the identifiers Unity needs. If you have a file with the same name, put it back **before** opening the project, because Unity deletes `.meta` files that have no matching asset. The adapted prefabs and edited sprites are not part of the original packs, so buying the packs does not fully restore the game.

## Code

The base of the dungeon generator (`Scripts/Delaunay.cs`, `Namespaces/Graph.cs`, `Scripts/Dungeon_generation_Scripts/MapGrid.cs`, and parts of `Scripts/Prim.cs` and `RoomsGenerator.cs`) is adapted from [DungeonGenerator](https://github.com/vazgriz/DungeonGenerator) by Ryan Vazquez. Its triangulation is in turn adapted from [delaunay-triangulation](https://github.com/Bl4ckb0ne/delaunay-triangulation) by Simon Zeni. Both use the MIT License:

```
Copyright (c) 2019 Ryan Vazquez
Copyright (c) 2015-2019 Simon Zeni (simonzeni@gmail.com)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Learning resources

- [Pixel Art Class](https://www.youtube.com/playlist?list=PLLdxW--S_0h4dlWUpl-TzBp-ulqK3NiM_) by AdamCYounis: the color palette and the animation process behind my own sprites. No files from the course are knowingly included.
