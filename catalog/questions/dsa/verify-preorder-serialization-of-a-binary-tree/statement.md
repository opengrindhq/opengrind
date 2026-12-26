A binary tree can be written as one string by listing its nodes in preorder: a node first, then everything in its left branch, then everything in its right branch. Each node is written as its value. Each empty spot where a child could go is written as `#`. Commas separate the items. A tree with no nodes is written as a single `#`.

<figure data-figure="question"></figure>

You are given such a string, `preorder`. Return `true` if it is the full listing of one binary tree, and `false` otherwise. Decide this without building the tree.

Every item is a value or a `#`. No item is empty, so there are never two commas in a row. Values may repeat.

## Constraints

- `1 <= preorder.length <= 10^4`
- Each value is a whole number from 0 to 100.
