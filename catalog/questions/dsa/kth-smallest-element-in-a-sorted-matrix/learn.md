## Pattern

A grid sorted along its rows and columns. You are asked for a value by its rank, and building the full sorted list is too much memory.

## Key insight

Once you pick a value x, the cells that hold x or less form a staircase in the grid. Walking from the top-right corner counts them in one pass. The answer is the smallest value x with at least k cells at or below it, and the search for x can go over the range of values.

## Questions that lead there

1. Where are the smallest and the largest cells in the grid?
2. If you pick a value x, how many cells hold x or less? Do you need to look at every cell to know?
3. Starting at the top-right corner, which way can you move when the cell is bigger than x?
4. If the count is at least k, what do you know about the answer? What if it is less than k?
5. Why must the answer be a value that is actually in the grid?

## Traps

- **Counting distinct values.** Ask what k counts when a value repeats. Let them run `dup-heavy`.
- **Dropping the rest of the grid.** Ask which cells can still be smaller than the ones you have looked at. Let them run `negative-grid`.
- **Ignoring the lower rows.** A few rows can hide the answer. Let them run `tall-trap`.

## Prerequisites

- Binary search over a range of integers.
- Walking a grid row by row.
- What rank means when values repeat.
