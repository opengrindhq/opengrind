## Pattern

Many sources spread outward at once, and each cell takes the distance of the first source that reaches it.

## Key insight

Growing the search one ring at a time means each water cell is reached first by its nearest land cell. The last cell reached is the farthest from all land.

## Questions that lead there

- Which land cell is nearest to a given water cell, and how would you find it for every water cell at once?
- If you grow outward one step at a time from all land, what does the first arrival at a cell tell you?

## Traps

- Looking only in the same row and column as a water cell misses land on a diagonal: `diagonal-gap`.
- Only spreading down and right misses land on the far side: `land-bottom-right`.
- Starting the search from just one land cell measures the wrong distances when there are several: `two-corner-lands`.
- Forgetting that a grid with no land, or no water, has no answer: `lone-water-cell` and `all-land-grid`.

## Prerequisites

Grids as graphs, queues, and the Manhattan distance between two cells.
