## Walk in order and relink

The list has to follow the order of a walk that handles the left subtree, then the node, then the right subtree. So walk the tree that way. As each node comes up, link it to the node visited just before it. Keep that earlier node in a variable called `prev`. The first node you see becomes the head.

Recursion would do this in a few lines, but a tree can be 100,000 levels deep, so use an explicit stack instead. Go left as far as you can, pushing each node. Pop one: it is next in order. Before you change its pointers, save its right child, because the right pointer is about to be reused. Then set `cur.left = prev`, set `prev.right = cur`, make `cur` the new `prev`, and continue from the saved right child.

On the first example, `[1, 2, 3, 4, null, 5, 6]`, node 1 has children 2 and 3, node 2 has left child 4, and node 3 has children 5 and 6. The walk order is 4, 2, 1, 5, 3, 6.

- Go left from 1 to 2 to 4. Pop 4: it becomes the head. Its saved right child is none.
- Pop 2: `2.left = 4` and `4.right = 2`. Right child none.
- Pop 1: `1.left = 2` and `2.right = 1`. Save right child 3.
- Go left from 3 to 5. Pop 5: `5.left = 1` and `1.right = 5`. Right child none.
- Pop 3: `3.left = 5` and `5.right = 3`. Save right child 6.
- Pop 6: `6.left = 3` and `3.right = 6`.

The list runs 4, 2, 1, 5, 3, 6, and the function returns 4.

Each node is pushed once and popped once, so the time is O(n). The stack holds at most the tree's height, so the extra space is O(h), which is O(n) for a lopsided tree. No new nodes are created: only pointers change.

## Constant extra space: a threaded walk

The stack can be avoided. When a node has a left subtree, find the last node of that subtree, the one reached by going right as far as possible. Point its right pointer back at the node. This temporary pointer lets the walk climb back up without a stack.

Start at the root. If the current node has no left child, visit it: link it to `prev`, then move to its right child, which is either a real child or a temporary pointer. If it has a left child, find the last node of the left subtree. If that node's right pointer is empty, set it to the current node and go left. If it already points at the current node, the left subtree is finished: clear the pointer, visit the current node, and move right.

Each edge is followed a constant number of times, so the time is still O(n) and the extra space is O(1). The temporary pointers are all removed before the walk ends, so the list is clean.
