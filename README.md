# TheArenaManagerFinal

A 2D top-down arena game made in Unity. The player moves inside a walled arena and tries to survive: enemies (−10) and bombs (−30) hurt the player, potions (+20) heal. Pressing **Space** attacks nearby enemies with a sword; each enemy is defeated after two hits.

**Controls:** WASD / arrow keys to move, Space to attack.

## OOP MAP

| # | Checklist item | Where (file → class) | Concepts |
|---|---|---|---|
| 1 | All fields private, 2 properties with a guard | All scripts. `Player.cs` → `Player.Health`, `Enemy.cs` → `Enemy.Health` (kept between 0 and max). Get-only: `IsAlive`, `IsDead` | Encapsulation, properties, `[SerializeField]` |
| 2 | Normal C# class with a parameterized constructor | `Weapon.cs` → `Weapon(string name, int damage)`, created in `Player.Start()` with `new Weapon("Sword", 25)` | Class & object, constructor, `this` |
| 3 | 1 base class, 3 child classes | `Interactable.cs` → `Interactable` (shared touch code). Children: `Enemy`, `Potion`, `Bomb` | Inheritance, `protected` |
| 4 | virtual / override called through a list of the base type | `Interactable.Describe()` is `virtual`, `Bomb` overrides it. `ArenaManager.cs` → `List<Interactable>` calls `item.Describe()` in a `foreach`. Also `Apply()` is overridden by all children | Polymorphism, `virtual`, `override`, `base` |
| 5 | Abstract base class + abstract method, interface used in 2 classes | `Interactable` is `abstract` with `abstract string GetDescription()`. `IDamageable.cs` → `TakeDamage()` implemented by `Player` and `Enemy`, used in `Player.Attack()` | Abstraction, interface |
| 6 | At least 6 own classes, no class does everything | `Player`, `Weapon`, `Interactable`, `Enemy`, `Potion`, `Bomb`, `ArenaManager` + interface `IDamageable` | Single responsibility |
