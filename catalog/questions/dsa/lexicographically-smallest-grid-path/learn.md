## Pattern

Dynamic programming on a grid, filled from the finish back, then a greedy walk that trusts the marks.

## Key insight

Right is always the smaller next cell, so take it whenever the finish can still be reached from there. Whether it can depends only on the cell to the right and the cell below.

## Questions that lead there

1. Show `question`. Where do the two routes first differ, and which cell is smaller there?
2. From any cell, which move gives the smaller next cell: right or down? Does that ever change?
3. So why not always go right when you can? Ask for a grid where that gets stuck.
4. What could a walk do when it is stuck? Show `back-up`, then step through it.
5. Why is the first route to finish also the smallest?
6. Which cell did it search twice? Could the second search end any differently from the first?
7. What does it depend on, whether a cell can reach the finish? Does the way you came in matter?
8. Which two cells must you know about first? So where would you start filling? Show `reach`, and ask for each mark before its step.
9. With every mark known, how do you choose each move? Show `walk`, then step through it.
10. Can this walk ever get stuck? What does a false mark on the start mean?

## Traps

- **Going right whenever it is open.** Let them run `dead-end-corner`. Ask what the top-right cell can do next.
- **Looking only one cell ahead.** They skip a cell only when both its moves are blocked. Let them run `dead-end-twice`, and ask what makes the cell beside the start a dead end too.
- **Going down first.** A smaller row wins, so down looks like the smaller move. It makes the row larger. Let them run `example-4`.
- **Walking before checking the start.** With no route, the walk goes down through walls. Let them run `example-2`.
- **Filling the marks from the top.** The cells to the right and below aren't known yet, so they read as false. Let them run `one-pair`.

## Prerequisites

- Loops over a grid, by row and column.
- Recursion, for the walk that backs up.
