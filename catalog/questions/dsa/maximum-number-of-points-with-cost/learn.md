## Pattern

Choose one cell per row of a grid. Each step from one row to the next pays a penalty that grows with the distance moved sideways.

## Key insight

Moving k columns costs exactly k, so a good score spreads sideways and loses one point per column. The best score that can reach a column from anywhere is therefore the larger of two sweeps, one from each side, each keeping a running best.

## Questions that lead there

1. For one row, what is the best score for each cell? Write that down for the first two rows.
2. To reach a cell in the next row, which cells above can you come from? What do you pay for each?
3. If you check every cell above, how many steps does each row cost? Is that fast enough for 10^5 cells?
4. When a cell moves k columns, the loss is k. What does that say about the best score you carry from farther away?
5. Can one pass from the left see the best score coming from the right?

## Traps

- **Greedy by row.** Ask: "If you start on the biggest cell of row 0, can a later row's best cell be too far away?" Let them run `greedy-start`.
- **Only moving one column.** Ask: "What if the best cell in the next row is far away?" Let them run `far-jump`.

## Prerequisites

- Two-dimensional arrays and row-by-row processing.
- Running maximums, and how a value shrinks as it is carried along.
