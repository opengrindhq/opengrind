In an infinite binary tree, every node has a letter for its gender, `M` or `F`. The root is the only node on level 1, and it is `M`. The children of every node on one level make up the next level.

- The left child of a node has the same letter as its parent.
- The right child has the opposite letter.

So an `M` node has children `M` and `F`, and an `F` node has children `F` and `M`. On each level, positions are counted from left to right, starting at 1.

Given two integers `n` and `k`, return the letter of the node at position `k` on level `n`: `M` or `F`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 50`
- `1 <= k <= 2^(n-1)`, the number of nodes on level `n`
