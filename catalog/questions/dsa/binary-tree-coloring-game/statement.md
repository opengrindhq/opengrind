A binary tree has `n` nodes, and `n` is odd. Each node has its own value, from 1 to `n`. The tree is given level by level, with `null` where a child is missing.

Two players color the nodes of this tree. Player 1 picks a value `x` and colors that node red. Then player 2 picks a different value `y` and colors that node blue.

After that they take turns, starting with player 1. On a turn, a player picks a node of their own color and colors one uncolored neighbour of it: its left child, its right child or its parent. A player who can't do this passes. The game ends when both players pass one after the other. The player with more colored nodes wins.

<figure data-figure="question"></figure>

You are player 2, and you know `x`. Return `true` if you can pick a `y` that makes you win, however well player 1 plays. Return `false` otherwise. When `n` is 1 there is no node left to pick, so the answer is `false`.

## Constraints

- `1 <= n <= 100`, and `n` is odd.
- `1 <= x <= n`
- Every value from 1 to `n` appears exactly once in the tree.
