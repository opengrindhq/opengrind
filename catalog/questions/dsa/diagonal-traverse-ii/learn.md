## Pattern

Group items by a key that stays the same along a line, then read the groups in order.

## Key insight

Cells on one anti-diagonal share the same row plus column. Scanning the rows from top to bottom puts each group in top-down order, so the one step left is reversing each group.

## Questions that lead there

1. Pick a cell. Which other cells lie on the same diagonal?
2. What is true about row plus column for all of them?
3. If you scan the grid row by row, what order do the cells of one diagonal arrive in?
4. The output wants the bottom cell first. How does that change the list you build?
5. How many lists do you need, and how do you know when to make a new one?

## Traps

- **Reading each diagonal top to bottom.** Ask which cell should come first on a diagonal. Let them run `two-by-two`.
- **Stopping at the first row's width.** Ask what happens when a later row is longer. Let them run `later-row-longer`.

## Prerequisites

- Two-dimensional arrays, and arrays whose rows have different lengths.
- Lists, appending, and reversing.
