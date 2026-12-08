You are given a grid `forest` where each cell represents one of three terrain types:
- `0` is an obstacle that cannot be stepped onto.
- `1` is open ground that you can walk through freely.
- A value greater than `1` represents a tree with that height. You can walk through any tree cell even before cutting it down.

You begin at the top-left cell `(0, 0)`. The trees must be cut down one by one in strictly ascending order of height. Cutting down a tree takes no steps and turns the cell into open ground. Each step allows you to move to an adjacent cell horizontally or vertically, provided the destination cell is not an obstacle.

Return the minimum number of steps needed to cut down every tree. If the start cell `(0, 0)` is an obstacle, or any tree cannot be reached in the required sequence, return `-1`. If the grid has no trees and the start cell is not an obstacle, return `0`.

## Constraints

- `m == forest.length`
- `n == forest[i].length`
- `1 <= m, n <= 50`
- `0 <= forest[i][j] <= 10^9`
- Heights of all trees are distinct.
