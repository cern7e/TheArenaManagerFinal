# TheArenaManagerFinal
In this 2D arena game, the player moves around the arena, evades and attacks enemies, and tries to survive by protecting their health. Touching an enemy costs health, potions heal the player, bombs explode for heavy damage, and pressing Space hits nearby enemies until they are defeated.

- **Main Character:** `Player`
- **Protected Value:** `Health` (with `IsAlive`)
- **Decreases It:** `Enemy`, `Bomb`
- **Increases It:** `Potion`
- **Data Class:** `Weapon`

- **Base Class:** `Interactable` (touch code + virtual `Apply`)
- **Child Classes:** `Enemy`, `Potion`, `Bomb` (each overrides `Apply`)

**Controls:** WASD / arrow keys to move, Space to attack.
