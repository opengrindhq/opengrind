You are given the root of a binary search tree and an integer `key`. Every value in the tree is different. A node's left side holds only smaller values, and its right side only larger ones.

Remove the node whose value is `key`, and return the root of the tree that is left:

- If the node has no children, remove it.
- If it has one child, that child takes its place, with everything below it.
- If it has two children, the smallest value on its right side takes its place. The node that held that value is removed from the right side by these same rules.

If no node holds `key`, return the tree unchanged. The tree may be empty, and removing its only node leaves it empty.

The picture shows the first example, where `key` is 4.

<figure data-figure="question"></figure>

## Constraints

- The tree has between `0` and `10^4` nodes.
- `-10^5 <= Node.val <= 10^5`
- Every node value is distinct.
- `root` is a valid binary search tree.
- `-10^5 <= key <= 10^5`
