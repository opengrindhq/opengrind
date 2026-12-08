## Pattern

Search every route through a grid, where each route may not reuse a cell.

## Key insight

Each cell can be used by many routes, so the search must give a cell back when its branch is finished. Mark a cell on the way in and unmark it on the way out.

## Questions that lead there

1. From a cell, how many neighbours can the next step go to? Does that change after the first step?
2. If the richest neighbour leads to a dead end, what does that tell you about choosing by gold alone?
3. Can a cell that one route used be used by another route as well?
4. What must you undo when a branch is finished, so that the next branch sees the grid as it was?
5. How many gold cells can there be, and how does that bound the routes?

## Traps

- **Taking the richest neighbour.** Ask what the richest cell next to the 10 leads to. Let them run `greedy-trap`.
- **Never unmarking.** Ask whether a cell used in one branch is free for the next one. Let them run `greedy-trap`.
- **Walking through empty cells.** Ask whether a cell with no gold may be entered. Let them run `two-clusters`.

## Prerequisites

- Grids as graphs: four neighbours, and staying inside the edges.
- Recursion, and undoing a change when a recursive call returns.
