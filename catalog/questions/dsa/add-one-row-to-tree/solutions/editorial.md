## Walk down to the level above the new row, then wrap each node

If `depth` is 1, the new row is a single node that becomes the root, and the old tree hangs off its left side.

Otherwise, the nodes that change are the ones on level `depth - 1`. Find them by walking down one level at a time from the root, keeping the list of nodes on the current level. Stop when you reach level `depth - 1`. Then, for each node in that list, make a new left node holding `val` whose left child is the node's old left child, and a new right node holding `val` whose right child is the node's old right child. Set them as the node's two children.

Take the first example, `[7, 4, 9, 3, null, null, 10]` with `val` 6 and `depth` 2. The new row is level 2, so the level above it is level 1, which holds only the root, 7. The root gets a new left node 6 with its old left subtree (4, with 3 under it) moved under it, and a new right node 6 with its old right subtree (9, with 10 on its right) moved under it. The result is `[7, 6, 6, 4, null, null, 9, 3, null, null, 10]` in level order, with nulls where a child is missing.

The walk visits each level once, so the work is O(n) time. The list of one level can hold up to about half the nodes, so the space is O(n).
