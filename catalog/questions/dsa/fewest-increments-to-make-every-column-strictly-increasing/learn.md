## Pattern

Greedy, one column at a time: go down from the top and give each cell the lowest number that works.

## Key insight

A cell has to beat the number the cell above ended at. Raise it to exactly one more than that, and only when it isn't already bigger.

## Questions that lead there

1. Show `question`. Which cells break the rule right now, and which cell does each one have to beat?
2. Does anything in column 0 matter to column 1?
3. You may only add 1 at a time. What is the plainest way to fix the grid? Show `sweeps`, then step through it.
4. Stop at the third sweep. The 4 in column 0 was fine before. What changed?
5. If one cell has to climb by 2,000, how many sweeps is that?
6. Take one column. Which cell can you settle first, and why will it never need another look?
7. Once the cell above is settled, what is the lowest number this cell can end at? Can you get there in one go?
8. Show `walk`, then step through it. At row 2 of column 0, the 4 is bigger than the 1 first given above it. Why does it still grow?
9. Would raising a cell higher than it needs ever save work further down?

## Traps

- **Comparing with the number first given above.** Ask: "You raised the middle cell. What does the bottom one have to beat now?" Let them run `stacked-ones`.
- **Stopping at equal.** Strictly increasing means bigger, so two equal cells still break the rule. Let them run `example-1`.
- **Starting each column as if a 0 sat above it.** A top cell of 0 then gets raised for nothing. Let them run `one-cell`.
- **Carrying the last number into the next column.** The top cell of a column has nothing to beat. Let them run `one-row`.

## Prerequisites

- Two nested loops over a grid, and reading a cell by row and column.
- Keeping a running value and a running total.
