## Pattern

Depth-first search with backtracking on a grid: grow a path one letter at a time, then step back and try the next cell.

## Key insight

A mark means "on this path now". Mark a cell when the path steps on it, and free it when the path steps back, so that every other path can use it. The number of paths from a cell is the sum over the cells it can step to.

## Questions that lead there

1. Show `question`. Which cells can hold the first letter of the word? Which cells can a path step to from there?
2. Suppose you build every path of the right length and compare its letters at the end. How many ways on does each step have? How much of that work is wasted when the second letter is wrong?
3. When should you check a letter, then? What does one wrong letter rule out?
4. Show `one-start`, then step through it. Stop at the first C. Is the search finished with this start?
5. How do you know how many paths there are from the A, once you know the number from each B?
6. The first letter can also be the third. What stops a path from using one cell for both? Ask for a guess, then show `forgets` and step through it.
7. A path has been counted, and the search steps back. Should its cells stay marked? Show `every-start`, then step through it.
8. How many ways on can a cell have? What does that say about the time, and what if the whole grid is one letter?

## Traps

- **Stepping straight back.** Ask: "May a path return to the cell it came from?" Let them run `revisit-trap`.
- **Never freeing a cell.** Ask: "This path is over. Who else may need its cells?" Let them run `example-2`.
- **Only four directions.** Ask: "Which neighbours does the statement list?" Let them run `diagonal-trap`.
- **Counting starts instead of paths.** Ask: "What if one start leads to two paths?" Let them run `dead-end-branches`.
- **Wrapping around the edge.** Ask: "Can a path go from one side of the grid to the other?" Let them run `wrap-row`.

## Prerequisites

- Grids as lists of rows, and checking that a cell is inside the grid.
- Recursion, and undoing a change before a call returns.
