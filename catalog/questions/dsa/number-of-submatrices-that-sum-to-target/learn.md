## Pattern

Fix two boundaries, shrink the grid to a line of numbers, then count matching runs on that line.

## Key insight

With the top and bottom rows fixed, each column adds up to one number, and a block is a run of those numbers. A run's sum is the difference of two running totals. So count how many earlier running totals sit exactly target below the current one. A table does this in one pass, instead of checking every run.

## Questions that lead there

1. How many blocks are there when a grid has only one row?
2. If you fix the top and bottom rows, what does each column contribute?
3. Once the columns are added into one line, how can you get the sum of a run from its start and end?
4. If you know the running total before a run and after it, what is the run's sum?
5. How can you count the matching starts for each end without looking back at all of them?

## Traps

- **Forgetting the empty start.** Ask: "What about a run that begins at the first column?" Let them run `one-cell-hit`.
- **Counting a repeated running total once.** Ask: "If two earlier starts give the same running total, how many runs do they make?" Let them run `negative-cancel`.
- **Skipping blocks inside one row.** Ask: "Is a single row a block?" Let them run `one-row-hit`.

## Prerequisites

- Running totals along a line of numbers.
- Counting with a hash map.
