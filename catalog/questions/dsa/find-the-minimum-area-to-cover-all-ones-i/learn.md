## Pattern

Running extremes: one pass over the grid keeps the smallest and largest row and column that hold a 1.

## Key insight

Each side of the smallest rectangle rests on a 1. So the highest, lowest, leftmost and rightmost ones settle it, and the rest of the grid doesn't matter.

## Questions that lead there

1. Show `question`. Which rectangle would you draw here, and what is its area?
2. How would you find it with no cleverness at all? Show `every-rectangle`, then step through it.
3. What does a red rectangle leave out? Why doesn't its small area help?
4. About how many rectangles does a grid of 1,000 rows and 1,000 columns have?
5. Say a rectangle holds every 1, but its top row is all zeros. Could a smaller one do the job?
6. So what must be true of each side of the smallest rectangle?
7. Start with a box around the first 1. The next 1 is outside it. Which sides move, and how far? Show `grow-to-each-one`, then step through it.
8. What happens when the next 1 is already inside the box?
9. The scan goes down the rows. Can the left side still move at a later row?

## Traps

- **Taking the width from the top and bottom rows only.** A 1 in a middle row can stick out further. Let them run `middle-row-sticks-out`.
- **Left from the first 1, right from the last 1.** The scan goes row by row, so the first 1 it meets need not be the leftmost. Let them run `example-4`.
- **Leaving out the plus one.** Ask how many rows lie from row 1 to row 1. Let them run `one-cell`.
- **Starting top and left at 0.** No 1 can be above or left of that, so those sides never leave the corner. Let them run `lone-middle`.

## Prerequisites

- Reading a grid by row and column with two loops.
- Keeping a running smallest and largest value.
