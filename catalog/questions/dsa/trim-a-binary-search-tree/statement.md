In a binary search tree, every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger.

You get the root of such a tree and two integers, `low` and `high`. Remove every node whose value is not from `low` to `high`, both ends included.

The nodes that stay keep their places relative to each other: if one was below another before, it still is. There is always exactly one tree that does this.

<figure data-figure="question"></figure>

Return the root of the trimmed tree. It can be a different node from the one you were given. If no value is in range, return an empty tree.

## Constraints

- The tree has between 1 and `10^4` nodes.
- `0 <= Node.val <= 10^4`, and no two nodes share a value.
- `0 <= low <= high <= 10^4`
