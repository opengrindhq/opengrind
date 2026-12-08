You get an integer `n`. Picture a tree built in stages. The two smallest trees, of orders 1 and 2, are each a single node. Every larger tree of order `k`, where `k` is at least 3, gets a fresh top node whose two children are the roots of a tree of order `k - 2` on the left and a tree of order `k - 1` on the right.

Two players, Ann and Ben, play on this tree. Ann moves first and they alternate. A move picks any node that is still attached and deletes that node together with everything hanging below it. The player who deletes the top node is the one who must give up.

Decide whether Ann can force a win against any defence from Ben. Return `true` if she can, and `false` otherwise.

## Constraints

- `1 <= n <= 10^5`
