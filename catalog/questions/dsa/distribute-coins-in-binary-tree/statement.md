You are given the root of a binary tree. Each node holds some coins, and a node may hold none. Together the nodes hold exactly as many coins as there are nodes.

In one move, you take one coin from a node and put it on a neighbouring node: its parent, or one of its children.

Return the fewest moves that leave exactly one coin on every node. If every node already holds one coin, the answer is `0`.

The tree is given as a level-order list, with `null` for a missing child. The picture below shows the fourth example, which needs 8 moves.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`, where `n` is the number of nodes.
- `0 <= Node.val <= n` for every node.
- The values of all the nodes add up to `n`.
