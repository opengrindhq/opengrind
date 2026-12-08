## Check each 3 by 3 block

A magic square here has nine cells holding 1 to 9, each once. The grid is at most 10 by 10, so there are at most 64 blocks. Checking each one is cheap, so no clever idea is needed for speed. Each block costs a fixed amount of work, so the whole job is O(rows · cols) time and O(1) extra space.

The check runs in two steps:

1. Look at the nine cells. If, sorted, they are exactly 1, 2, ..., 9, go on. Otherwise the block is not magic.
2. Add the three rows, the three columns and the two diagonals. In a block that holds 1 to 9, every line must add to 15, since the nine numbers total 45 and three equal lines share that total. Any line that is not 15 means the block is not magic.

Walkthrough on the first example, `[[2, 7, 6, 1], [9, 5, 1, 3], [4, 3, 8, 9]]`. There are two blocks, one starting at column 0 and one at column 1.

- Block at column 0: cells 2, 7, 6, 9, 5, 1, 4, 3, 8. Sorted, they are 1 to 9. Rows give 15, 15, 15. Columns give 15, 15, 15. Diagonals give 2 + 5 + 8 = 15 and 6 + 5 + 4 = 15. Magic, so it counts.
- Block at column 1: cells 7, 6, 1, 5, 1, 3, 3, 8, 9. The value 1 repeats, so it is not magic.

The answer is 1.
