## Pattern

Read the list as arrows from position to position. The arrows form separate loops, so mark positions as you pass them and walk each loop once.

## Key insight

No value repeats, so each position has one arrow out and one arrow in. Paths never join, and every path closes where it began. Every start on a loop gives the same set.

## Questions that lead there

1. Show `question`. Start at position 0 and write its set by hand. What tells you to stop?
2. How would you find the largest set with no cleverness at all? Show `every-start`, then step through it.
3. Look at the rows for starts 0 and 2 in that grid. What did the second walk tell you?
4. How many steps could that take for 100,000 values?
5. Show `loops` up to the arrows. How many arrows can lead into one position, and why?
6. So can two paths ever join? What shape must every path make? Now show the loops.
7. While you walk one loop, what do you need to remember about each position? Show `close-loop`, then step through it.
8. When a walk reaches a marked position, which position must that be?
9. What should you do with a start that is already marked? Show `skip-marked`, then step through it.
10. How many steps do all the walks take together?

## Traps

- **Starting only at position 0.** Ask: "Does every loop pass through position 0?" Let them run `walk-from-zero-trap`.
- **Trusting position 0 because its set has one value.** Ask which positions the walk from 0 can ever reach. Let them run `start-away-from-zero`.
- **Stopping when the value drops.** Ask what happens when the next value is smaller than the position you stand on. Let them run `climb-then-drop-trap`.
- **Counting only moves to a new position.** This misses the start itself. Ask how big the set is when a position holds its own number. Let them run `identity`.

## Prerequisites

- Lists and reading a value by its position.
- A loop that ends on a condition, not after a fixed count.
