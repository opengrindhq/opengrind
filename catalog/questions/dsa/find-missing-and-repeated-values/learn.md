## Pattern

Compare what the grid holds with the full range it should hold, using totals, so everything they share cancels.

## Key insight

Two unknown numbers need two facts. The totals differ by repeated minus missing. The totals of the squares differ by that same difference times repeated plus missing. So a division gives the sum, and the sum and the difference give both numbers.

## Questions that lead there

1. Show `question`. Which number came twice, and how did you check that one never came?
2. If the values were sorted, what would a clean grid read like? Show `sort-walk`, then step through it.
3. What does the walk know when a value is bigger than the one it expected? And when it is smaller?
4. Do we need the order at all? Show `tally`, then step through it.
5. The counts take one place for every number. What could we keep instead, if we may keep only a few numbers?
6. Take the full range's total away from the grid's total. What cancels, and what is left? Show `cancel`, then step through it.
7. The difference is 5. Which pairs of numbers fit? Show `two-lines` up to its first step.
8. What second total, over the same cells, gives a different fact? How does the difference of two squares factor?
9. Step through the rest of `two-lines`. Why do the two lines share only one cell?

## Traps

- **The smallest number is missing.** A check for gaps between neighbours never looks below the first value. Let them run `missing-first`.
- **The largest number is missing.** A pass over the counts that stops one short never reaches it. Let them run `missing-last`.
- **The largest number is repeated.** A list of counts with no place for `n * n` breaks on it. Let them run `repeat-max`.
- **The difference is negative.** Ask what happens when the repeated number is the smaller one. Let them run `example-3`.
- **The squares overflow.** Ask how large their total gets for a grid of 50 by 50. Let them run `corner-grid`.

## Prerequisites

- Reading every cell of a grid with two loops.
- The formula for 1 + 2 + ... + N.
- Solving for two numbers from their sum and their difference.
