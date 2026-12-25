You are given the root of a binary tree. Every node holds `0` or `1`.

<figure data-figure="question"></figure>

Remove every subtree that holds no `1`. A subtree is a node together with all the nodes below it. The nodes that stay keep their values, and each stays on the same side of its parent.

Return the root of the tree that is left. If no node holds a `1`, return an empty tree.

Trees are written in level order: top to bottom, left to right, with `null` for a missing child.

## Constraints

- The tree has `1` to `200` nodes.
- Each node's value is `0` or `1`.
