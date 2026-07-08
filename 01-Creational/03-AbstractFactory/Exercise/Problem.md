# Exercise: Abstract Factory

## Problem statement

You're building a game that ships in two **themes**: a **Medieval** theme and a **SciFi** theme. Each theme has a matching family of game objects, and you must never mix themes (no laser gun in a medieval castle).

Each theme provides two kinds of object:
- an **Enemy** — has a `string Describe()` method.
- a **Weapon** — has a `string Attack()` method.

The families:

| Kind | Medieval | SciFi |
|---|---|---|
| Enemy | `Orc` → "An orc snarls and raises its axe." | `Alien` → "An alien hisses and extends its tentacles." |
| Weapon | `Sword` → "You swing the sword for 10 damage." | `LaserGun` → "You fire the laser gun for 25 damage." |

## Requirements

1. **Abstract Products**: `IEnemy` (with `Describe()`) and `IWeapon` (with `Attack()`).
2. **Concrete Products**: `Orc`, `Alien`, `Sword`, `LaserGun` per the table.
3. **Abstract Factory**: `IThemeFactory` with `CreateEnemy()` and `CreateWeapon()`.
4. **Concrete Factories**: `MedievalFactory` (produces `Orc` + `Sword`) and `SciFiFactory` (produces `Alien` + `LaserGun`).
5. **Client**: a `Game` class that takes an `IThemeFactory` in its constructor, creates one enemy and one weapon from it, and has a method `string StartBattle()` returning both the enemy's description and the weapon's attack line. `Game` must **not** name any concrete class.

## What to build

Fill in `Exercise/Solution/Program.cs`. In `Main`:
- Build a `Game` with the `MedievalFactory` and print `StartBattle()`.
- Build a `Game` with the `SciFiFactory` and print `StartBattle()`.
- (Ideally loop over both factories with the *same* client code, the way the example does — that's the whole point.)

## The test that proves you got the pattern right

1. **Family consistency:** Is it *structurally impossible* for `Game` to end up with an `Orc` and a `LaserGun` together? (It should be — because everything comes from the single injected factory.)
2. **Adding a new family** (say a `PostApocalyptic` theme with a `Raider` + `Crossbow`): can you do it by only *adding* classes, without editing `Game`, `IThemeFactory`, or the existing factories? (Yes = correct.)
3. Where is the *single* place in your `Main` that decides which concrete family is used?

## Things to think about

- How is this different from Factory Method? (Hint: count the creation methods on your factory, and count how many product *kinds* come out as a matched set.)
- The README notes Abstract Factory is great at adding new *families* but awkward at adding new *product kinds*. Convince yourself: what would you have to touch to add a third product kind, say `IArmor`, to every theme?

Share your solution when ready and I'll review it against the pattern's intent.
