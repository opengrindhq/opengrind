## Pattern

Breadth-first search on a grid: visit cells in order of their distance from the start, and stop at the first target that comes up.

## Key insight

A queue hands out cells in order of their steps from the entrance. So the first exit to come off is the nearest one, and no cell needs a second visit.

## Questions that lead there

1. Show `question`. Which cells are exits, and why is the orange one not an exit?
2. How would you find the nearest exit with no cleverness at all? Show `every-route`, then step through it.
3. Look at the cells each route goes through. How often do you walk the same ones again?
4. What if we visit each cell once, and return the first exit we meet? Show `first-exit`, then step through it.
5. Where did that walk go past the nearer exit?
6. In what order should we visit cells, so that the first exit we meet is always the nearest?
7. What could hold the cells that are waiting, so the nearest always comes out first? Show `rings`, then step through it.
8. The search sees the exit on the right border before it returns. Why doesn't it return 4 there?
9. A cell already has a number. Can a later neighbour ever give it a smaller one?
10. How do you know that no exit can be reached?

## Traps

- **Counting the entrance as an exit.** Ask how many steps the entrance is from itself. Let them run `border-entrance-trap`.
- **Returning the first exit a deep walk meets.** Ask whether the first exit found must be the nearest. Let them run `dfs-trap`.
- **Measuring in a straight line.** Ask whether you can walk through the wall. Let them run `long-way-round`.
- **Forgetting that an exit can be cut off.** Ask what happens when the queue runs empty. Let them run `exit-behind-wall`.
- **Marking a cell when it leaves the queue.** Ask how many neighbours could add it before then. The answer stays right, but on an open maze the queue fills with repeats.

## Prerequisites

- Queues: adding at one end and removing from the other.
- Grids as a list of rows, and checking that a neighbour is inside the grid.
