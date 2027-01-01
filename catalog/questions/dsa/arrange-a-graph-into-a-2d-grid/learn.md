## Pattern

Breadth-first search from two corners, used as coordinates: two step counts give a row and a column.

## Key insight

From the top left corner, a node's steps are its row plus its column. From the top right corner, the columns count the other way. The two counts together fit exactly one cell.

## Questions that lead there

1. Show `question`. What do the links tell you, and what is missing?
2. How would you fill a grid by trial? What must a node be joined to before it can go in a cell? Show `fill`, then step through it.
3. At the step where nothing fits, which choice was the wrong one? How many cells ago was it made?
4. Which cells of a grid have exactly two neighbours?
5. Call one of those the top left. How many steps is it to row 1, column 2? To any row and column?
6. What does the farthest node tell you about the size? Show `two-corners` and step to the size.
7. Several nodes are 2 steps from the corner. What second fact would tell them apart?
8. Which corner should you count from next, and how do you recognise it? Step through the rest of `two-corners`.
9. As you move one column right, what happens to each count? Show `place`, then step through it.
10. What changes when the grid is a single row?

## Traps

- **Assuming a square.** Ask how many columns 15 nodes have. Let them run `three-by-five`.
- **Taking any other corner as the second one.** Ask how far each of the other three corners is from the first. Let them run `three-by-five`.
- **Taking the farthest corner as the second one.** Ask whether the second count can then tell apart two nodes with the same first count. Let them run `example-1`.
- **Forgetting the single row.** Ask how many neighbours the end of a path has. Let them run `example-2`, then `one-by-seven`.

## Prerequisites

- Breadth-first search on a graph, counting steps.
- Building neighbour lists from a list of edges.
