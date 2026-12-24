You are given the root of a binary tree and two different values, `x` and `y`. Every value in the tree is different, and both `x` and `y` are in it.

The root is at depth 0, and each child is one deeper than its parent. Two nodes are cousins when they are at the same depth and have different parents.

<figure data-figure="question"></figure>

Return `true` if the nodes holding `x` and `y` are cousins, and `false` otherwise.

## Constraints

- The tree has between 2 and 100 nodes.
- `1 <= Node.val <= 100`
- No two nodes share a value.
- `x != y`
- `x` and `y` are both in the tree.
