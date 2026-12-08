## Pattern

The room is a graph whose nodes are open cells, but the robot only sees one cell at a time. Exploring a graph you cannot see means walking it, and undoing each step as you finish a branch.

## Key insight

Each cell can be explored once if the robot remembers which cells it has seen. Stepping back the way it came undoes the last step, so the robot can continue the search from the cell above.

## Questions that lead there

- What does the robot learn when it tries to move, and what does it learn when the move fails?
- If the robot has finished one neighbour, how does it reach the next one?
- Where is the robot after exploring a dead end, and how could it get back to the cell it entered from?
- How does the robot know a cell is already done, so it never walks in a circle?

## Traps

- `plus-shape`: a walk that never returns stops at the top arm of the plus and misses the rest.
- `corridor-wide`: the walk stops at the far end and never comes back to the west cells.
- `ring-wide`: the walk must not go round the ring forever; the record of seen cells stops it.

## Prerequisites

Grid walks, breadth-first and depth-first search, and keeping track of which cells have been visited.
