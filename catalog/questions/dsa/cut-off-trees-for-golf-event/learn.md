## Pattern

Breadth-first search on a grid, run once for each leg of a trip whose stops are in a fixed order.

## Key insight

The heights fix the order of the trees, so the trip splits into legs that don't affect each other. Each leg is a shortest path between two known cells, and the answer is the sum.

## Questions that lead there

1. Show `question`. Which tree must you cut first, and do you ever get to choose?
2. After you cut a tree, where are you standing? Does it matter how you got there?
3. So what is the best trip made of?
4. How would you measure one leg quickly? Show `straight-count`, then step through it.
5. Which leg came out too short, and why?
6. From the leg's first cell, which cells are exactly 1 step away? Which are 2?
7. What could hold the cells that are waiting, so the nearest always comes out first? Show `search-legs`, then step through it.
8. On the second leg, why may the route go through tree 4?
9. A cell already has a number. Can a later neighbour ever give it a smaller one?
10. What does it mean if the queue runs empty before the tree gets a number?

## Traps

- **Counting rows and columns.** Ask what happens when an obstacle stands in between. Let them run `detour-trap`.
- **Treating uncut trees as obstacles.** Ask what the statement says about walking through a tree. Let them run `walk-through-tree-trap`.
- **Forgetting a blocked start.** Ask what happens when the first cell is a 0. Let them run `start-blocked`.
- **Keeping the numbers from the last leg.** Ask where those steps were counted from. Let them run `example-4`.
- **Cutting trees in grid order.** Ask which tree is the shortest. Let them run `reverse-sorted-line`.

## Prerequisites

- Sorting a list of items by one of their values.
- Queues: adding at one end and removing from the other.
- Grids as a list of rows, and checking that a neighbour is inside the grid.
