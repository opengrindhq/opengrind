## Pattern

Count the paths into each cell by adding the counts of the cells one move before it. This is dynamic programming on a grid, filled from the bottom row up.

## Key insight

The last move into a cell came from below or from the left, never both. So its count is the sum of those two, plus one in the bottom row, where a path can start. Paths stop in the rightmost column, so its counts go to the answer and never up.

## Questions that lead there

1. Show `question`. Where may a path start, which moves can it make, and when does it stop?
2. From one empty cell, how would you count the ways to go on? What should a cell in the rightmost column answer?
3. Show `every-path`, then step through it. Which cell is asked again and again, and does its answer ever change?
4. How would the calls grow on a large open grid? What would save the work?
5. Turn it around: how did a path arrive at a cell? Which two counts do you add, and what is added in the bottom row?
6. In which order can you visit the cells so both counts are ready?
7. Show `count-in`, then step through it. Why does the last cell of the top row get nothing from the three paths below it?
8. Once a row is finished, which older counts are still read? Show `two-rows`, then step through it.
9. Why does the last place of each kept row stay zero?

## Traps

- **Climbing the rightmost column.** Ask: "This path is already in the last column. Can it move again?" Let them run `climb-right-edge`.
- **Starting only at the bottom left cell.** Ask: "Which other cells can a path start on?" Let them run `right-column-start`.
- **Skipping a blocked cell in a single list.** Ask: "What does that place still hold after you skip it?" Let them run `blocked-top-left`.
- **Starting a path in every row.** Ask: "Where does the question let a path begin?" Let them run `no-start`.

## Prerequisites

- A list of strings read as a grid, and nested loops.
- A function that calls itself, and where it stops.
- Taking a remainder after each addition.
