## Pattern

Count how many rows have a join at each position, then stand the line where the count is largest.

## Key insight

A line cuts one brick in every row, except the rows that have a join exactly there. So the bricks crossed are the number of rows minus the rows with a join at that position. The best line stands where the most rows have one.

## Questions that lead there

1. Show `question`. Pick a position for the line. In which rows does it cut a brick, and in which doesn't it?
2. How would you find the best position with no cleverness at all? Show `every-line`, then step through it.
3. In a column of the grid, what do the cells without a cross have in common?
4. If you know how many rows have a join at a position, how many bricks does the line there cross?
5. How many positions would you try if one brick were two billion wide? How many of them have a join?
6. Walking along one row, how do you work out where its joins are?
7. Which brick's end must you leave out, and why?
8. What do you need to remember about each position as you go from row to row? Show `count-joins`, then step through it.
9. What does the count say when every row is a single brick?

## Traps

- **Only the top row.** Ask: "Must the best line stand at a join of the top row?" Let them run `first-row-trap`.
- **Counting the wall's side.** Ask: "Does the end of a row's last brick count as a join?" Let them run `one-brick-rows`.
- **Overflow.** Ask: "How wide can a row be, and what does a 32-bit total do to the positions?" Let them run `overflow-row`.

## Prerequisites

- Hash maps for counting.
- Running totals (prefix sums) over an array.
