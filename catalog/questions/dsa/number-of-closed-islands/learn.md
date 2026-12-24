## Pattern

Flood a grid from its edge to rule out the islands that can't count. Then count the islands that are left, one flood for each.

## Key insight

Every island that isn't closed has a cell on the edge, so a walk round the edge finds all of them. Mark those islands whole, and any land with no mark belongs to a closed island.

## Questions that lead there

1. Put up `question`. Which islands here are closed, and how can you tell?
2. The cell at row 1, column 3 touches edge land at a corner. Does that stop it being closed?
3. You find a land cell inside the grid. What do you know about its island so far?
4. Put up `first-cell`. Before the last step, ask what this version will return, and what it should return.
5. Where must every island that isn't closed have a cell? So where could you look to find them all?
6. Put up `floods`. After the two edge steps, ask what is true of every land cell with no mark.
7. Now the scan meets land with no mark. Why can you add one straight away, with no check?
8. The scan reaches the island's second cell. Why doesn't the count go up again?
9. How do you mark a whole island from one cell? Put up `spread`. Before each step, ask which cells will join.
10. How many times can one cell go on the stack? What does that make the cost?

## Traps

- **Judging an island by its first cell.** Ask: "Does the rest of the island stay off the edge too?" Let them run `border-hook`.
- **Checking only some of the edges.** Ask which sides the edge pass covers. Checking only the first and last columns, or only the top row and left column, fails `bottom-touch`.
- **Joining islands that touch at a corner.** Ask whether two cells that meet only at a corner are one island. Let them run `diagonal-touch`.
- **Counting cells, not islands.** Adding one for each unmarked land cell, without marking its island, returns 3 on `example-1`. The answer is 1.

## Prerequisites

- Grids as lists of rows, and checking that a cell is inside the grid.
- A stack: the last item put on is the first taken off.
