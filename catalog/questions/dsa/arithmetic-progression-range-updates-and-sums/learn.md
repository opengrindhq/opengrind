## Pattern

Range updates that add a growing amount, with range sums asked in between. Store the changes at the ends of each range, and sum them with prefix sums.

## Key insight

An update adds a straight line over its range. Write the line as a constant plus a multiple of the position. Each part is a range add, so keep both as difference arrays. Then the sum of any prefix comes from a short formula over four running totals. Keep each running total in a Fenwick tree, so that each update and each sum takes logarithmic time.

## Questions that lead there

1. Work out one update on a short row. Does the amount added change from cell to cell?
2. If it does, what is the change per cell? Is it a constant, a multiple of the position, or both?
3. A range add on a plain difference array costs one step at each end. Could you do the same for each part of the line?
4. To answer a sum, you need the total added up to a position. How does a difference array give you that?
5. Summing a prefix of a difference array takes a loop. Which running totals would let you skip that loop?

## Traps

- **Forgetting the offset.** Every cell in the range gets the same amount. Ask what the first and last cell of an update get. Let them run `offset-trap`.
- **Skipping zero values.** A zero value still adds the growing part to the cells after the first. Ask what the second cell of an update gets when val is zero. Let them run `pair-zero-value`.
- **Forgetting to undo the change after the range.** Every cell past the end keeps growing. Let them run `mixed-small`.

## Prerequisites

- Prefix sums and difference arrays.
- A Fenwick tree (binary indexed tree) for prefix sums with point updates.
- Sums of consecutive numbers, and simple algebra with them.
