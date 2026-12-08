## Combine the two smallest

Think of each symbol as a leaf in a binary tree. A symbol's code is the path from the root to its leaf: a 0 for each step left and a 1 for each step right. Codes with no prefix problems are exactly the leaves of such a tree, so the job is to build the tree whose total of frequency times depth is smallest.

Build it from the bottom up. Start with one single-leaf piece per symbol, each weighted by its frequency. Repeatedly take the two lightest pieces and join them under a new node weighted by their sum. Each join pushes every symbol underneath one bit deeper, so the join adds its own weight to the total. Joining the two lightest pieces first adds the least possible at every step.

When one piece is left, it is the root. Walk down from the root, adding 0 for a left step and 1 for a right step, and write the path at each leaf.

Walk through example-1, with frequencies 5, 9, 12, 13, 16 and 45:

| Join | Pieces joined | New weight | Cost added |
|---|---|---|---|
| 1 | 5 and 9 | 14 | 14 |
| 2 | 12 and 13 | 25 | 25 |
| 3 | 14 and 16 | 30 | 30 |
| 4 | 25 and 30 | 55 | 55 |
| 5 | 45 and 55 | 100 | 100 |

The costs add to 224 bits. The tree gives 45 the code 0, 12 the code 100, 13 the code 101, 16 the code 111, 5 the code 1100 and 9 the code 1101.

There are n - 1 joins, and each heap operation costs O(log n). The total is O(n log n) time and O(n) space.

Fixed-width codes are the tempting shortcut. They are simple, but they give rare symbols as many bits as common ones, so they lose whenever the frequencies are uneven enough, as in 1, 1, 1, 100.
