## Pattern

Count the routes into each cell by adding the counts of the cells one move before it. This is dynamic programming on a grid, with blocked cells held at zero.

## Key insight

Every route into a free cell ends with a move down from the cell above or a move right from the cell to its left, never both. So its count is the sum of those two. A blocked cell counts zero, and that zero stops routes from passing through it.

## Questions that lead there

1. Show `question`. Which moves can the robot make, and which cells must it avoid?
2. Ask how many routes run from a cell to the finish. What can the first move be? What should a blocked cell answer, and a step off the grid?
3. Show `every-route`, then step through it. Which cell is asked twice, and what happens under it each time?
4. How would the calls grow on a large open grid? What would save the work?
5. Turn it around: what can the last move into a cell be? So how does a cell's count follow from two others?
6. The top row has a block in it. How many routes reach the free cell past the block?
7. Show `table`, then step through it. Which two cells does each new cell read, and what does a blocked cell pass on?
8. Which counts does the table still need once a row is done? Why must one row be filled left to right?
9. In one row, what does a blocked cell's place hold just before you reach it? Show `one-row` and step to the block in the bottom row.

## Traps

- **Filling the top row with ones.** Ask: "The top row has a block. How does the robot reach the cells past it?" Let them run `first-row-wall`.
- **Skipping a blocked cell without writing zero.** Ask: "In one row, what does that place still hold after you skip it?" Let them run `top-and-bottom-blocks`.
- **Giving the start one route before checking it.** Ask: "What if the robot's first cell is blocked?" Let them run `blocked-start`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- A function that calls itself, and where it stops.
- Counting the routes in a grid with no blocked cells helps, but isn't needed.
