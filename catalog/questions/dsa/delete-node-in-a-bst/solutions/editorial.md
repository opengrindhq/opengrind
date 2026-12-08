## Search, then splice the node out

Walk down from the root. At each node, compare the key with the node's value and go left or right. The walk ends at the node holding the key, or at an empty spot, in which case the tree stays as it is.

When the key is found, there are three cases:

- No left child: the right subtree takes the node's place.
- No right child: the left subtree takes the node's place.
- Two children: the smallest value on the right is just above every value on the left and below the rest of the right side. Copy it into this node, then remove that value from the right subtree. Removing it is a walk down the left edge of the right subtree, and the node it was in is replaced by its own right child.

On the first example, `root = [8, 4, 12, 2, 6, 10, 14]` with `key = 4`, the node 4 has two children. The smallest value on its right is 6, which has no left child. Copy 6 into the node, then remove the old 6, which is a leaf. The result is `[8, 6, 12, 2, null, 10, 14]`.

Each step goes down one level, so the time is O(h), where h is the height of the tree. The recursion holds one frame per level, so the extra space is O(h). For a balanced tree of n nodes, h is about log n.
