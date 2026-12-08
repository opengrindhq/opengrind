## Pattern

Each stretch of standing dominoes sits between two pushes, and only those two pushes decide what happens to it.

## Key insight

A stretch between two pushes that point the same way is filled with that direction. A stretch between two pushes that point at each other is split down the middle. Each half goes to the push that reaches it, and an odd middle domino is reached by both at the same second, so it stays standing. A stretch whose pushes point away from each other is left alone. A stretch at an end of the line is treated the same way, as if an L stood just before the line and an R just after it. One scan over the pushes handles every stretch.

## Questions that lead there

1. How far does a single push travel, and what can stop it?
2. For a stretch of standing dominoes, which pushes can change it?
3. What happens to the stretch when both pushes point the same way?
4. What happens when they point at each other, and what decides the middle?
5. So how many pushes does one scan need to look at?

## Traps

- **Giving an odd middle to one side.** Ask who reaches the middle domino first. Let them run `one-middle-trap`.
- **Breaking a tie by picking a side.** Ask what a domino that is equally near two pushes should do. Let them run `wide-middle-trap`.
- **Simulating without a stop.** Ask how many seconds the slowest chain could need. Let them run `wide-open-line`.

## Prerequisites

- Scanning a string once, looking at each character and the one before it.
- Filling part of a list with a value over a range.
