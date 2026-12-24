## Pattern

Flood a grid from its edge inward, always from the lowest cell still waiting. A min-heap hands you that cell, so each cell's water level is final the first time you reach it.

## Key insight

The waiting cells ring everything not reached yet, so water inside must cross one of them to get out. The lowest one is where it gets out first. A new neighbour's level is the larger of that cell's level and its own height.

## Questions that lead there

1. Show `question`. Where can water leave this grid, and which cells can never hold any?
2. Pick one inner cell. How high can its water stand? Show `way-out`, then step through it up to the straight lines.
3. Does water have to leave in a straight line? Now show the way that turns.
4. For one way out, which cell on it decides when the water escapes? And with many ways out, which way matters?
5. If you knew the levels of a cell's four neighbours, what would its own level be?
6. How could you use that rule when you know only the edge? Show `settle`, then step through it.
7. Why did one cell need a second pass? What would a long winding pool do to this?
8. Which cells' levels do you know for certain at the start? Of those, which one tells you something about its neighbour inside?
9. What do you do with a neighbour that is lower than that level? With one that is taller? Show `flood`, then step through it.
10. Once a cell is reached, could a later way to it be lower? Why not?
11. Which structure hands you the lowest waiting cell quickly?

## Traps

- **Rows on their own.** Ask whether water in a row can drain up or down. Let them run `row-drain-trap`.
- **Straight lines only.** Ask whether a way to the edge has to be straight. Let them run `rays-trap`.
- **Putting a cell back at its own height.** Ask at what level water leaves a full cell, its floor or its surface. Let them run `example-4`.
- **Forgetting to mark the edge cells as seen.** They would be reached again from inside and counted as holding water. Let them run `example-3`.

## Prerequisites

- Grids as graphs, with up to four neighbours for each cell.
- A heap, for "the smallest item first".
- Shortest paths, where here a route costs its highest cell and not the sum.
