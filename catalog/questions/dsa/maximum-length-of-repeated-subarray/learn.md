## Pattern

Dynamic programming over two arrays: a table with a cell for every pair of values, one from each array, where each cell grows from the cell one row up and one column left.

## Key insight

Ask how long the shared run is that ends exactly at a pair of values. If the values match, it is one longer than the run ending one position earlier in both arrays. If they differ, no shared run ends there, so it is 0. The answer is the largest cell, wherever it is, and only the row above is ever read.

## Questions that lead there

1. Show `question`. Which run of values is in both arrays? Does it start at the same position in each?
2. How would you find the longest one with no cleverness at all? Show `every-start`, then step through it.
3. At the step where both starts are 4, what did an earlier scan already compare? How bad does that get for two arrays of 1,000 equal values?
4. Now look at where a run ends. If the two last values differ, can any shared run end with them?
5. If they match, which shorter run does this one go on from? How much longer is it?
6. So what should one cell of a table hold, and which one cell does it read?
7. Show `run-table`, then step through it. Before each step, ask what the cell will be. Where 9 meets 6, ask what happens to the run of 2.
8. The last 9 matches 9. Why is that cell 1 and not 3? Which cell holds the answer?
9. Which rows does a new row read? Show `two-rows`, then step through it. Why must the best be kept on its own?

## Traps

- **Keeping the old run after a mismatch.** Ask what a broken run is worth to the next pair of values. Let them run `stale-run-trap`.
- **Finding the longest shared subsequence.** Ask whether the shared values must sit side by side in both arrays. Let them run `subsequence-trap`.
- **Lining the arrays up position by position.** Ask where the shared run may start in each array. Let them run `shift-match`.
- **Returning the last cell.** Ask whether the longest run must end at the ends of both arrays. Let them run `example-4`.

## Prerequisites

- Arrays, and reading them by position.
- Two nested loops, and a table filled row by row.
