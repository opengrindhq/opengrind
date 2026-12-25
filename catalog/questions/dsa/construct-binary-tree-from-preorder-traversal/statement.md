You are given two lists, `pre` and `leaf`, that describe a **full binary tree**: a binary tree where every node has either two children or none.

- `pre` holds the values of the nodes in **preorder**: a node first, then its whole left subtree, then its whole right subtree.
- `leaf[i]` is `true` when the node of `pre[i]` is a leaf, and `false` when it has two children.

Build the tree and return its root.

<figure data-figure="question"></figure>

Values can repeat and come in no particular order.

## Constraints

- `1 <= pre.length <= 999`, and the length is odd.
- `leaf.length == pre.length`
- `-10^9 <= pre[i] <= 10^9`
- The two lists always describe a full binary tree.
