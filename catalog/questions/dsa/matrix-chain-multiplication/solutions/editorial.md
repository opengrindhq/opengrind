Any grouping of the chain ends with one last multiplication. That join splits the chain into a left block and a right block. Each block is best grouped on its own, so the best cost for a block is the best split point plus the best costs of its two sides.

**Try every last multiplication.** For a block, try every place where the last join could fall. Solve both sides the same way and add the cost of the join. This is correct, but the same blocks are solved again and again, and the number of groupings grows exponentially.

**Cheapest cost for every block.** Keep a table where entry `[i][j]` is the cheapest cost to multiply matrices `i` through `j`. Fill blocks of two first, then blocks of three, and so on, so both sides of any split are ready. A split after matrix `k` costs the two sides plus `dims[i] * dims[k + 1] * dims[j + 1]`, the join of a `dims[i] x dims[k + 1]` matrix with a `dims[k + 1] x dims[j + 1]` matrix. The time is O(n^3), and the space is O(n^2).

**Walkthrough.** Take dims `[10, 20, 5, 30]`, so three matrices. Pairs cost `[0][1] = 1000` and `[1][2] = 3000`. The full chain has two splits. Splitting after the first matrix costs 0 + 3000 + 10 * 20 * 30 = 9000. Splitting after the second costs 1000 + 0 + 10 * 5 * 30 = 2500. The table entry is 2500.
