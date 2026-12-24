You are given a grid `forest`. Each cell holds one number:

- `0` is an obstacle. You can't step on it.
- `1` is open ground.
- Any larger number is a tree of that height. No two trees have the same height.

You start at the top-left cell, `(0, 0)`. Each step moves one cell up, down, left or right. You can walk through a tree's cell at any time, even before you cut the tree.

Cut down every tree, from the shortest to the tallest. Cutting a tree takes no steps, and its cell becomes open ground.

<figure data-figure="question"></figure>

Return the fewest steps needed to cut every tree. Return `-1` if the start cell is an obstacle, or if some tree can't be reached. If the start is not an obstacle and there are no trees, return `0`.

## Constraints

- `m == forest.length`
- `n == forest[i].length`
- `1 <= m, n <= 50`
- `0 <= forest[i][j] <= 10^9`
- All tree heights are different.
