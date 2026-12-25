You are given the root of a binary tree with integer values. Return the tree written as one string.

Write each node as its value, followed by its children. The left child comes first, then the right child. Each child's whole subtree goes inside its own pair of parentheses.

<figure data-figure="question"></figure>

Most missing children write nothing:

- A node with no children is just its value, such as `7`.
- A node with only a left child writes one group, such as `9(4)`.

A node with only a right child writes `()` first, in place of the missing left child, such as `9()(4)`. Without it, the right child would read as a left child.

## Constraints

- `1 <= number of nodes <= 10^4`
- `-1000 <= node value <= 1000`
- Values may repeat.
