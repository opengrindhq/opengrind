## Pattern

Count how many rows share each position, then pick the position that the most rows share.

## Key insight

A line crosses a row unless it runs along a join in that row. So at any position, the bricks crossed are the rows minus the rows that have a join there. The best line is the position with the most joins.

## Questions that lead there

1. In one row, which positions let a line pass without cutting a brick?
2. How do you name a position on the wall, so that two rows can be compared?
3. For one position, how many bricks does the line cut? How does that relate to the joins?
4. If you add up the joins of every row, what does each position's count tell you?
5. Which position should the line use?
6. Why must the wall's left and right sides be left out?

## Traps

- **Only the top row.** Ask: "Must the best line start at a join in the top row?" Let them run `first-row-trap`.
- **Counting the wall's side.** Ask: "Does the right side of a row count as a join?" Let them run `one-brick-rows`.
- **Overflow.** Ask: "How wide can a row be, and what does a 32-bit total do to the positions?" Let them run `overflow-row`.

## Prerequisites

- Hash maps for counting.
- Running totals (prefix sums) over an array.
