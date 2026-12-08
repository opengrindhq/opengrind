## Pattern

Shortest route on an unweighted grid. Explore outward from the start, one move at a time.

## Key insight

Each move costs the same, so the cells closest to the start come off the line first. The first food cell you reach is therefore the closest one, and you never need to look further.

## Questions that lead there

1. Starting from the start cell, which cells are one move away? Which are two moves away?
2. If you walk greedily toward the food, what happens when a wall is in the way?
3. Which cell should be looked at first, the one found most recently or the one found earliest?
4. If you add a cell to the line, how do you stop it being added again later?
5. When you first reach food, is there any shorter route still unexplored?

## Traps

- **Walking straight at the food.** A wall can force the route to move away first. Let them run `detour-around-wall`.
- **Taking the first food depth first search reaches.** That route need not be the shortest. Let them run `long-way-first`.
- **Diagonal moves.** Only up, down, left and right are allowed. Let them run `diagonal-only`.

## Prerequisites

- Grids as graphs: each cell has up to four neighbours.
- A first-in, first-out line of items.
