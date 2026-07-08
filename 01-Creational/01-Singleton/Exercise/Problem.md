# Exercise: Singleton

## Problem statement

You're building a small in-memory **print spooler** for an office app. Requirements:

1. There must be exactly **one** `PrintSpooler` instance for the entire application (it represents the one physical printer queue).
2. It should expose a method `Enqueue(string document)` that adds a document name to an internal queue, and prints `"Queued: {document}"`.
3. It should expose a method `PrintNext()` that:
   - Removes the next document from the front of the queue (FIFO order).
   - Prints `"Printing: {document}"`.
   - If the queue is empty, prints `"Nothing to print."` instead.
4. It should expose a read-only property `PendingCount` showing how many documents are currently queued.
5. The spooler must be accessed via `PrintSpooler.Instance` — no public constructor should be callable from outside the class.
6. It should be thread-safe (use the `Lazy<T>` approach from the example).

## What to build

Create a new console project (or a single `.cs` file, your choice) in this `Exercise` folder — e.g. `Exercise/Solution/Program.cs` — that:

- Implements `PrintSpooler` as a Singleton per the rules above.
- In `Main`, simulate at least two different "departments" (e.g. two classes, `HRDepartment` and `FinanceDepartment`, similar to `OrderService`/`PaymentService` in the example) that both grab `PrintSpooler.Instance` and enqueue a few documents each.
- Then call `PrintNext()` a few times and print `PendingCount` before/after to prove everything is going through the same shared queue.

## Things to think about while you solve it

- Where does the private constructor go, and why can't anything outside the class call `new PrintSpooler()`?
- What would break if you made the constructor public?
- Why does `Lazy<T>` make this thread-safe without you writing a `lock` yourself?

When you're done, share your code and I'll review it against the pattern's intent (not just "does it run") — I'll check for thread-safety, correct encapsulation, and whether the single-instance guarantee actually holds.
