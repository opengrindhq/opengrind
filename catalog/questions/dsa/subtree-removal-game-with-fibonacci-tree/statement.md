You get an integer `n`. Picture a tree built in stages. The tree of order 0 is empty, and the tree of order 1 is a single node. Every larger tree of order `k`, where `k` is at least 2, is a fresh top node with the tree of order `k - 2` below it on the left and the tree of order `k - 1` below it on the right. So the tree of order 2 is a top node with one child, on the right.

Two players, Ann and Ben, play on this tree. Ann moves first and they alternate. A move picks any node that is still attached and deletes that node together with everything hanging below it. The player who deletes the top node loses.

Decide whether Ann can force a win against any defence from Ben. Return `true` if she can, and `false` otherwise.

## Constraints

- `1 <= n <= 10^5`
