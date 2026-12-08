You are given the root of a binary tree, plus two integers `val` and `depth`. Add a new row of nodes, each holding `val`, so that the new row sits at level `depth`. The root is at level 1.

Build the new row as follows:

- If `depth` is 1, the new row is one node holding `val`, and it becomes the new root. The whole old tree hangs off that new root's left side.
- Otherwise, take every node `cur` at level `depth - 1`. Give `cur` two new nodes, each holding `val`. The new left node becomes `cur`'s left child, and the old left subtree of `cur` moves down under it. The new right node becomes `cur`'s right child, and the old right subtree of `cur` moves down under it. A missing subtree stays missing.

Return the root of the changed tree.

## Constraints

- The tree has between `1` and `10^4` nodes.
- The tree has at most `10^4` levels.
- `1 <= depth <= (number of levels in the tree) + 1`
- `-100 <= Node.val <= 100`
- `-10^5 <= val <= 10^5`
