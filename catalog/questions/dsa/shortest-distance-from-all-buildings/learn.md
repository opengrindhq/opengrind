## Pattern

Find the cell closest to a set of targets on a grid, where walls force walking routes.

## Key insight

A search from one building measures the walking distance to every empty cell at once. Doing that once per building is cheaper than doing it once per cell, and a cell counts only if every building reached it.

## Questions that lead there

1. Why can't you use straight-line gaps when walls are in the way?
2. How many searches would you need if you started one from every empty cell?
3. Could you run one search per building instead? What would that give you for each cell?
4. How do you know a cell can serve every building, and what should you do about cells that only some reach?
5. What should the answer be if no cell passes that test?

## Traps

- **Straight-line gaps.** A wall makes the walk longer than the gap. Let them run `edge-detour-around-wall`.
- **Cells reached by only some buildings.** Such a cell has a small total but cannot serve all of them. Let them run `edge-walled-off`.
- **No valid cell.** The answer is -1, not zero. Let them run `edge-no-empty-land`.
- **Walking through a gap next to a building.** A search must not step onto buildings or obstacles. Let them run `edge-obstacle-beside-building`.

## Prerequisites

- Breadth-first search on a grid, and why it gives shortest walking distances.
- Two-dimensional arrays and bounds checks.
- Counting how many searches a solution performs.
