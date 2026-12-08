## Pattern

Compare what the grid holds with what a full, clean grid would hold, using totals rather than every pair.

## Key insight

Two unknowns need two facts. The sum of the cells is off from the clean total by repeated minus missing. The sum of the squares is off from the clean squares total by repeated squared minus missing squared. Dividing the second difference by the first gives repeated plus missing, and the two together give both values.

## Questions that lead there

1. What is the total of 1 to n squared, and what does it change to when one value is doubled and another is dropped?
2. So what does the difference between the real total and the clean total tell you?
3. Is that one fact enough to name both values? What else do you know?
4. How would a second total, built from the same cells, change the picture?
5. Can you factor the difference of two squares, and what does that give you?

## Traps

- **Missing value at the start.** A gap check between neighbours never sees a value below the smallest one. Let them run `missing-first`.
- **Missing value at the end.** A count that stops one short never checks the largest value. Let them run `missing-last`.
- **Largest repeated value.** When the repeated value is the top of the range, a list sized one too small fails. Let them run `repeat-max`.

## Prerequisites

- Summing a grid and comparing it to a formula.
- Solving two equations with two unknowns.
- Integer division that comes out exact.
