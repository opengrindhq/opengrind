## Pattern

A running value carried in one direction, so each answer is built from the answer beside it.

## Key insight

The largest value to the right of a position is either the largest value to the right of the next position, or the next position's own value. So one value, carried leftward, answers every position.

## Questions that lead there

1. For one position, which values count?
2. If you already know the largest value after position 5, how does that help with position 4?
3. Should a position see its own value when it looks to the right?
4. Which end of the list has nothing after it, and what should it hold?
5. In which direction do you have to walk so the answer for each position is ready when you need it?

## Traps

- **Taking only the next value.** Ask whether the largest value to the right is always the one next to the position. Let them run `zigzag`.
- **Stopping at the first larger value.** Ask what a position should take when nothing after it is larger. Let them run `peak-middle`.
- **Counting the position itself.** Ask whether a position's own value belongs in its answer. Let them run `single`, where that bug gives a value instead of -1.

## Prerequisites

- Loops that run backwards through a list.
- Keeping a running maximum.
