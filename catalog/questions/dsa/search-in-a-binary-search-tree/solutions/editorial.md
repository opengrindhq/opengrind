## Check every node

Visit the nodes one at a time, starting from the root, and stop at the first node that holds `val`. Its subtree is the answer. If the walk ends first, the answer is null.

This never uses the order of the tree, so it is always correct. In the worst case every node is visited, which takes O(n) time. The stack holds at most the height of the tree, so the space is O(h).

## Step left or right by comparison

The tree is ordered, so a single comparison decides the side. Start at the root. If the node holds `val`, you are done. If `val` is smaller, the only place it can be is the left subtree. If it is larger, the only place is the right subtree. Move to that child and repeat.

Each step discards one whole side of the tree, so the walk never visits more nodes than the height. It takes O(h) time and O(1) space. In a balanced tree that is about log n steps.

Take the tree 20, 8, 30, 4, 12, 25, 40 and look for 25. Compare with 20: 25 is larger, so step right to 30. Compare with 30: 25 is smaller, so step left to 25. It matches, and the subtree rooted at 25 is the answer. Only three nodes were compared.
