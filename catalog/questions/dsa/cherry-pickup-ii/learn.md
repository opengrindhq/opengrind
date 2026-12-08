## Pattern

Two walkers move through the same grid one row at a time. Track the pair of positions, row by row, and keep the best total for each pair.

## Key insight

After each row, what the robots did earlier does not matter. Only the two columns they stand in do. So one table indexed by those two columns carries the whole history forward, and each row's table comes from the row above.

## Questions that lead there

1. How many different walks does a robot have for a field of 70 rows? How many pairs of walks is that for two robots?
2. Does the cherry total so far depend on how the robots got to their columns, or only on where they are now?
3. If you know the best total for every pair of columns on one row, how would you get the best totals for the next row?
4. What happens to a cell that both robots reach? How many times should its cherries count?
5. How many neighbouring pairs of columns can a pair on the row above come from, and how do the edges change that?

## Traps

- **Taking the richest cell each time.** Ask what the other robot needs and what the richest cell gives up later. Let them run `greedy-trap`.
- **Counting a shared cell twice.** Ask what happens when both robots stand in one cell. Let them run `shared-cell-trap`.
- **Stepping off the field.** Ask what a robot in the first or last column can reach. Let them run `small-pair`.

## Prerequisites

- Two-dimensional arrays and walking them row by row.
- Filling a table where each entry depends on a few entries from the row before.
