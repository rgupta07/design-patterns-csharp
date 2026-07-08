# Design Patterns in C# — Learning Path

Working through the Gang of Four design patterns in C#, organized by category. Each pattern folder is self-contained:

```
<Pattern>/
  README.md            <- explanation of the pattern + core C# implementation
  Example/              <- a runnable console project demonstrating it
  Exercise/
    Problem.md           <- a problem statement to solve on your own
    Solution/            <- runnable console project scaffold for your solution
```

To run any example or solution: `cd` into its folder and run `dotnet run`.

## Progress

### Creational
- [x] [01-Singleton](01-Creational/01-Singleton/README.md)
- [x] [02-FactoryMethod](01-Creational/02-FactoryMethod/README.md)
- [x] [03-AbstractFactory](01-Creational/03-AbstractFactory/README.md)
- [ ] 04-Builder
- [ ] 05-Prototype

### Structural
- [ ] 01-Adapter
- [ ] 02-Bridge
- [ ] 03-Composite
- [ ] 04-Decorator
- [ ] 05-Facade
- [ ] 06-Flyweight
- [ ] 07-Proxy

### Behavioral
- [ ] 01-ChainOfResponsibility
- [ ] 02-Command
- [ ] 03-Interpreter
- [ ] 04-Iterator
- [ ] 05-Mediator
- [ ] 06-Memento
- [ ] 07-Observer
- [ ] 08-State
- [ ] 09-Strategy
- [ ] 10-TemplateMethod
- [ ] 11-Visitor

## Why this order?

- **Creational first** — these patterns control *how objects get created*, which is the most foundational concern. Singleton is the simplest possible pattern (no relationships between multiple classes, just controlled instantiation), so it's the natural starting point.
- **Structural second** — once you can create objects sensibly, the next question is how to compose them into larger structures without creating rigid, fragile designs.
- **Behavioral last** — these govern how objects *communicate and share responsibility* at runtime, which builds on being comfortable with both creation and composition.

Within each category, patterns are ordered roughly from simplest/most-standalone to more involved/composite ones.
