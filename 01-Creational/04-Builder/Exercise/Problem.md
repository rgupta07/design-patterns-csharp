# Exercise: Builder

## Problem statement

You're modeling a **burger** for a fast-food ordering system. A burger has:

| Field | Required? | Default | Notes |
|---|---|---|---|
| `Bun` | **required** | — | e.g. "sesame", "brioche", "gluten-free" |
| `Patties` | optional | `1` | number of patties |
| `Cheese` | optional | `false` | |
| `Toppings` | optional | empty | additive: lettuce, tomato, onion, ... (can add several) |
| `Sauces` | optional | empty | additive: ketchup, mustard, mayo, ... (can add several) |
| `MakeCombo` | optional | `false` | adds fries + drink |

Build this with a **fluent builder** (the everyday C# flavor — method chaining + a final `Build()`). No Director needed for this one.

## Requirements

1. **Product** — a `Burger` class that is **immutable** (all getters, no public setters). Its constructor should be `internal` (or otherwise not the primary way callers create one) so people go through the builder. Give it a `ToString()` that prints a readable summary.

2. **Builder** — a `BurgerBuilder` class:
   - The **required** `Bun` is a **constructor parameter** of the builder (`new BurgerBuilder("brioche")`), so you cannot start building a burger without one.
   - Optional fields are set via chainable methods, each returning `this`:
     `Patties(int)`, `Cheese(bool)` (or a no-arg `WithCheese()`), `AddTopping(string)`, `AddSauce(string)`, `Combo(bool)` (or `AsCombo()`).
   - A `Build()` method that:
     - **validates** — e.g. `Patties` must be `>= 1`; throw an `InvalidOperationException` with a clear message if not (feel free to add another rule of your own).
     - constructs and returns the immutable `Burger`.

3. **Usage** in `Main`:
   - Build a fully-loaded burger (multiple toppings, multiple sauces, cheese, combo) and print it.
   - Build a minimal burger (just a bun, everything else default) and print it.
   - (Optional) Wrap a `Build()` call that violates a validation rule in a `try/catch` and print the caught message, to show the gate works.

## The test that proves you got the pattern right

- Can a `Burger` ever exist in a half-built or invalid state from outside the builder? (It shouldn't — no public setters, validation lives in `Build()`.)
- Are the optional steps **order-independent** and **readable** at the call site (no `true, false, true` boolean soup)?
- Is the one truly-required field impossible to omit? (It's a builder constructor param, so yes.)

## Things to think about

- Why put the required field on the builder's *constructor* rather than as another chainable `Bun(...)` method?
- Where does validation belong, and why is `Build()` the right gate rather than each setter?
- The README mentions C# `record`s with `init` setters can replace some builders. For *this* burger — with additive `AddTopping`/`AddSauce` collections and validation — why is a hand-written builder still a reasonable choice over a plain object initializer?

Share your solution when ready and I'll review it against the pattern's intent.
