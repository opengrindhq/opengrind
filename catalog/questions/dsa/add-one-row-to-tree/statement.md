You are given the root of a binary tree and two integers, `val` and `depth`. Add a new row of nodes at level `depth`, each holding `val`. The root is level 1.

<figure data-figure="question"></figure>

- If `depth` is 1, make one new node. It becomes the root, and the whole old tree becomes its left subtree.
- Otherwise, give every node on level `depth - 1` two new children. The node's old left subtree becomes the left subtree of its new left child. Its old right subtree becomes the right subtree of its new right child. A new child whose old subtree was missing gets nothing on that side.

The other side of each new node stays empty. Return the root of the changed tree.

Values in the tree may repeat, and `val` may already be in it. When `depth` is one more than the number of levels, the new row is a new bottom level.

## Constraints

- The tree has between `1` and `10^4` nodes.
- The tree has at most `10^4` levels.
- `1 <= depth <= (number of levels in the tree) + 1`
- `-100 <= Node.val <= 100`
- `-10^5 <= val <= 10^5`
