## Pattern

Every position points to one next position. Measure each chain of positions once, and keep the largest.

## Key insight

Each position has exactly one next position, so chains never merge. A walk that comes back to a position you already measured has closed its own loop, so the rest of that chain is already known.

## Questions that lead there

1. Write the set for position 0 in the first example by hand. What tells you to stop?
2. Do two starting positions inside the same set give the same answer?
3. If you already measured a set, how many of its positions do you still need to start from?
4. What do you need to remember about each position you have passed?
5. How many steps does each position cost in total, across all the walks you do?

## Traps

- **Starting at position 0.** Ask: "Does every set pass through position 0?" Let them run `walk-from-zero-trap`.
- **Starting at position 0 when it sits in a short loop.** Ask which positions the walk from 0 can ever reach. Let them run `start-away-from-zero`.
- **Following only the climb.** Ask what happens when the next value is smaller than the position you stand on. Let them run `climb-then-drop-trap`.

## Prerequisites

- Lists and indexing by position.
- Following a pointer from one element to the next.
