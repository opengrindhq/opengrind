## Pattern

A suffix maximum: one running value carried from the right end, so each answer is built from the answer beside it.

## Key insight

The largest value after a position is the larger of two numbers: the next position's own value, and the next position's answer. So one value, carried leftward, answers every position.

## Questions that lead there

1. Show `question`. For one position, which values count? Does its own value count?
2. How would you fill the new list with no cleverness at all? Show `every-look`, then step through it.
3. Compare two rows of the grid that sit together. How many of the looks are new?
4. Suppose you already know the answer for position 3. What else do you need for position 2?
5. So which position should be answered first, and what does it hold? Show `one-new-value`, then step through it.
6. How much do you have to remember as you move left?
7. At each position, what do you do first: write the answer, or compare the position's own value? Show `walk-left`, then step through it.

## Traps

- **Taking only the next value.** Ask whether the largest value after a position is always the one beside it. Let them run `zigzag`.
- **Stopping at the first larger value.** Ask what a position should get when nothing after it is larger than its own value. Let them run `peak-middle`.
- **Counting the position itself.** This happens when the running largest is raised before the answer is written. Let them run `single`, where that gives 9 instead of -1.
- **Starting the running largest at zero.** Ask what the last position would then hold. Let them run `single`.

## Prerequisites

- Loops that run backwards through a list.
- Keeping the largest value seen so far.
