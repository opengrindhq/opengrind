A binary search tree is a binary tree where every node's left subtree holds only smaller values and its right subtree holds only larger values. All values are distinct positive integers.

The tree is given level by level, with `null` for a missing child. A leaf is a node with no children.

<figure data-figure="question"></figure>

A tree is a Dead End when some leaf has no room for a new node. That means no positive integer that is not already in the tree could be added as its left child, and none could be added as its right child, while the tree stays a binary search tree. The new integer has no upper limit.

Return `true` if the tree is a Dead End, otherwise `false`.

## Constraints

- `1 <= number of nodes <= 10^5`
- `1 <= value of each node <= 10^5`
- All values are distinct.
