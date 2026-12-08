Consider a binary tree whose root sits at depth 0, where each node one step below another sits one depth deeper. Every value in the tree is different.

You are given the root and two different values, `x` and `y`, both present in the tree. Report whether their nodes are cousins: they must share a depth, yet have separate parents.

Return `true` if they are cousins, and `false` otherwise.

## Constraints

- The tree holds between two and one hundred nodes.
- `1 <= Node.val <= 100`
- No two nodes share a value.
- `x != y`
- `x` and `y` are both present in the tree.
