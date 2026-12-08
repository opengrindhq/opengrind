A string of parentheses is valid when it is not empty and its brackets can be matched up: every `(` pairs with a `)` that comes after it, every `)` pairs with a `(` that comes before it, and the pairs never cross.

You are given an `m` by `n` grid. Each cell holds one bracket, either `(` or `)`. A path starts at the top-left cell and ends at the bottom-right cell. At each step it moves one cell down or one cell right. Reading the cells on the path in order gives a string of brackets.

Return `true` if at least one path gives a valid string, and `false` otherwise.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 100`
- `grid[i][j]` is either `(` or `)`
