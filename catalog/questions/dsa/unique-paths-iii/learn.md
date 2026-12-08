## Pattern

A search over walks: try each move, go as far as the rules allow, and undo the move when that branch is done.

## Key insight

The grid is small, so the walks are few. The rule that every walkable cell must be covered is what sets the count: a walk is only worth counting when its length already matches the number of walkable cells. A cell used by one branch must be free again for the next, which is why the mark is undone when a branch ends.

## Questions that lead there

1. What must be true of a walk for it to count? Is reaching the finish enough?
2. How many cells must the walk cover? How can you know that when the finish is reached?
3. From a cell, which moves are allowed, and which of them are already used?
4. When one branch fails, what should the next branch be able to use?
5. What should happen when the walk reaches the finish too early?
6. Why does a grid of at most 20 cells make the search affordable?

## Traps

- **Counting any walk to the finish.** Ask: "Does a walk that skips a cell still count?" Let them run `uncovered-trap`.
- **Moving only right and down.** Ask: "Which moves does the question allow?" Let them run `leftward-trap`.
- **Forgetting to free a cell.** Ask: "After one branch ends, which cells should be free?" Let them run `backtrack-trap`.
- **Walking on past the finish.** Ask: "If the walk steps on the finish with cells still unvisited, may it carry on?" Let them run `finish-in-the-middle`.

## Prerequisites

- Recursion, and how a call returns a count to its caller.
- Grids as graphs, with each cell linked to its neighbours.
- Marking and unmarking state as a search enters and leaves a cell.
