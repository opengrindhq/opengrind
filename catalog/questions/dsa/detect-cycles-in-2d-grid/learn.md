## Pattern

Search each piece of linked cells once, and remember for every cell which cell it was reached from.

## Key insight

Every marked cell already has one way in from the start. A marked neighbour that isn't the cell we came from is a second way in, and two ways in make a loop.

## Questions that lead there

1. Show `question`. Trace the loop with a finger. What makes it a loop, and not only a line of equal letters?
2. Your code sees one cell and its four neighbours. What could it notice when it has gone round a loop?
3. Suppose we mark each cell we reach, and call any marked neighbour a loop. What happens on two equal cells in a row? Show `false-alarm`, then step through it.
4. Which marked neighbour should be ignored? What must each cell remember for that?
5. Now a marked neighbour turns up that is not the one we came from. How did it get its mark? Show `two-ways-in`, then step through it.
6. At the last step of `two-ways-in`, name the two ways from the start to the red cell.
7. One search covers one piece. How do we make sure no piece is missed, and none is searched twice? Show `every-piece`, then step through it.
8. The question asks for at least four cells. Why does the code never count them?
9. How many times can one cell join the queue? What does that make the cost?

## Traps

- **Calling every marked neighbour a loop.** The cell we came from is always marked. Let them run `two-in-a-row`.
- **Looking only for a two by two block.** A loop can go round other letters. Let them run `ring-around-one`.
- **Forgetting to compare letters.** Then all the cells join into one piece. Let them run `diagonal-only`, where no two equal letters share a side.
- **Comparing only the row of the cell we came from.** On a flat line, every neighbour is then skipped. The rest of the line starts a second search, which meets the first one's marks. Let them run `example-3`.
- **Leaving out the lower bound check.** In Python, row −1 is the last row, so a cell can meet itself. Let them run `one-cell`.
- **Clearing the marks before each search.** A long piece is then searched again from each of its cells. Ask what that costs on a piece of 125,000 cells.
- **Writing the search as recursion.** A long winding piece makes the calls as deep as the piece is long. Ask what happens to the call stack, and what a queue changes.

## Prerequisites

- Walking a grid by rows and columns, and staying inside its edges.
- A queue, and marking what a search has visited.
