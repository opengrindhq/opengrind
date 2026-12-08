A binary tree has some nodes, and each node holds some coins. The coins add up to exactly the number of nodes, so there is one coin for every node.

In one move, you take a coin from a node and put it on a neighbouring node: its parent, or one of its two children. Find the fewest moves that leave every node holding exactly one coin.

The tree arrives as `root`, written level by level, with `null` where a child is missing. Return the number of moves.

## Constraints

- `1 <= n <= 100`, where `n` is the number of nodes.
- `0 <= Node.val <= n` for every node.
- The values of all the nodes add up to `n`.
