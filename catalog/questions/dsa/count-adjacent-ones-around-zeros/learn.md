## Pattern

One pass over a grid, with a look at the four neighbours of each cell that matters.

## Key insight

Only the cells right beside a zero can touch it. So each zero needs at most four looks, and every touching pair is found once, from its zero.

## Questions that lead there

1. Show `question`. Pick the zero in the middle. How many 1s touch it?
2. Now pick the zero in the top left corner. How many cells are there to look at?
3. How would you find every touching pair with no cleverness at all? Show `every-pair`, then step through it.
4. What do all the crossed-out boxes have in common?
5. For one zero, which cells could possibly touch it?
6. So what should we do at each zero, and what at each 1? Show `look-around`, then step through it.
7. The top right 1 is counted twice. Is that right?
8. Why is no touching pair counted twice?

## Traps

- **Looking only right and down.** Ask where else a 1 could be. Let them run `one-above-zero`.
- **Counting each 1 only once.** Ask what a 1 between two zeros should add. Let them run `single-row`.
- **Reading outside the grid.** In Python, index -1 reads the other end of the row. Let them run `single-row` without the check that the column is not negative.
- **Counting the diagonals.** Let them run `ring-around-zero`: eight 1s are near the zero, but only four touch it.

## Prerequisites

- Reading a grid by row and column with two loops.
- Checking that an index is inside a list before using it.
