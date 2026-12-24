## Pattern

Breadth-first search on a grid, run once from each target, with the results added up in every cell.

## Key insight

A walk is as long in both directions. So one search from a building gives its distance to every empty cell it can reach. Add the searches up, and trust a cell's total only if every building reached it.

## Questions that lead there

1. Show `question`. If the house stood at row 0, column 1, how far would each building be?
2. Could you get those distances from the positions alone? What gets in the way?
3. How would you find the best cell with no cleverness at all? Show `each-cell`, then step through it.
4. Which land did each of those searches walk? How many searches is that on an open 50 by 50 grid?
5. How long is the walk from a building back to the house? So where else could a search start?
6. What does one search from a building tell you? Show `searches`, and step through the first search only, unless they want more.
7. Why is the first distance a cell gets the shortest one?
8. You now have one distance per building for each cell. What do you need to keep? Show `add-up`, then step through it.
9. The cell at row 1, column 3 has a total of 1. Is it the best house? Show `pick`, then step through it.
10. What should you return if no cell passes that check?

## Traps

- **Believing a total with a building missing.** Ask: "How many buildings are in that total?" Let them run `edge-walled-off`.
- **Straight-line distance.** Ask what stands between the two buildings. Let them run `edge-detour-around-wall`.
- **Walking through a building.** A search may start on a building, but it steps only onto empty land. Let them run `edge-buildings-in-a-row`.
- **Returning 0 when there is no house.** Ask what best holds if no cell passes. Let them run `edge-no-empty-land`.

## Prerequisites

- Grids stored as lists of rows, and checking that a neighbour is inside the grid.
- A queue: join at the back, leave from the front.
- Breadth-first search from one start.
