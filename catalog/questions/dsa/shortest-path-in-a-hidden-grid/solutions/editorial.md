## Map the grid first, then measure on the map

The grid is hidden, so the program must first learn it. It can only ask about the four neighbours of the cell it stands on, and it can only move into an open neighbour. Once it has learned every open cell reachable from the start, the question becomes a shortest path on a grid it can see.

The first step is a depth-first walk over the reachable cells. From each cell, try the four directions in turn. If a neighbour is neither recorded as open nor as a wall, ask whether the robot can move there. If it can, move there, record the cell, and continue the walk from it. When a cell's four directions are used up, step back to the cell the walk came from. The walk records each open cell by its position relative to the start, and it records the target when it stands on it. Each cell is asked about once, so the walk makes only a few calls per cell.

The second step measures distances on the recorded map with a breadth-first search from the start. Each open neighbour is reached one step further than the cell it was found from, so the first time a cell is reached gives its shortest distance. The answer is the distance to the target, or -1 if the target was never found.

Walk through example-2. The walk records six open cells: the start, the cell below it, and the three cells to the right of that, then the cell up and to the right. The map gives the start a distance of zero, the cell below it one, and so on, so the target is five moves away.

The walk is O(m * n) in time and space, since each cell is recorded once. The breadth-first search over the recorded map takes the same time.
