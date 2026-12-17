# Contributing to tlcmod-1.1

A tConfig mod for Terraria 1.1 that ports content from the legacy console, mobile and other versions. See `README.md` for what it adds and the README inside each folder for sprite and code status.

## Building and testing
1. Put the folder in `ModPacks`.
2. Open ModPack Builder and select the mod's number.
3. Test in game. There are no automated tests, so say what you tested and what you did not.

The builder stops at the first error, so there may be more after the one you fix.

## Files
Each content type has its own folder. Files with the same name belong together.

| Folder | Contents |
|---|---|
| `Item/` | items and armor: `Name.png`, `Name.ini`, `Name.cs` |
| `NPC/` | enemies, bosses and pets: `Name.png`, `Name.ini`, `Name.cs` |
| `Projectile/` | projectiles and pet projectiles |
| `Buff/` | buffs, pet buffs |
| `Gore/` | gore sprites |
| `Tile/` | banners and trophies |
| `Global/` | world hooks (`World.cs`), 1.2 structures |

- `.png` is the sprite, `.ini` holds the stats and recipe, `.cs` holds the code.
- Armor pieces that draw on the player need extra sprites (`Name Head`, `Name Arms`, `Name Body`, `Name Legs`).
- Update the table in the folder's `README.md` when you add a sprite or code.

## How tConfig code works
- Files hold **bare members**: no `class`, `namespace` or `using` lines.
- Armor and accessories use `Effects(Player player)` and `SetBonus(Player player)`. NPCs use hooks such as `SpawnNPC` and `NPCLoot`.
- Item stats go in the `.ini` under `[Stats]` and recipes under `[Recipe]`. Set `bodySlot=-2` for custom armor pieces.
- Do not rely on the wiki alone. I would recommend looking at my [tConfig wiki](https://github.com/MrPoloGit/unofficial-tconfig-wiki)

## Code style

**Layout**
- Indent with 4 spaces, never tabs.
- Opening braces go on their own line.
- Line endings are CRLF.
- Keep lines under about 160 characters. For a long condition:
  - Name parts of it as `bool`s when they mean something (`hasSupport`, `isDry`).
  - Keep the order that protects tile reads. Do not read a tile before the check that guards it.
  - If the same condition repeats, make it a method.
  - Otherwise, wrap before `&&` or `||`.

**Names**
- Files and content: the 1.1 or console name, in Title Case, spelled as in the original game.
- Locals and parameters: `camelCase`, describing the value (`bestDistance`, not `num1`).
- Gore names match the NPC, such as `Orca Gore 1`.

**Values**
- Use content that exists in the older versions being backported.
- Avoid bare numbers for tile and item IDs when a name works, and say what an approximation stands for in a comment (for example `ammoCost80` plus `ammoCost75` for about 40% ammo saved).
- Balance values (damage, defense, value, rarity) should follow the original game. Say where you got them if you are not sure.

**Comments**
- Keep them to one line, and say why, not what, max of 3 lines.
- Do not leave commented-out code. The exception is temporarily disabled code.

## Filing Issues
- Look at existing ones
- Include details
    - tConfig Version
    - Mods loaded
    - How bug was encountered

## Creating a PR
- Take a look at existing issues and reference an issue in the PR description if you are resolving it
- The mod builds and you have tested the change.
- Make one change at a time, so a problem is easy to trace.
- Update `README.md` or the folder `README.md` if content or status changed.
- Do not commit the built `.dll`. The `.ini` files are content, so those are fine.
- Write a short commit message that says what changed.
- Open PR, it will be looked in due time
- Keep your PR up to date with main
