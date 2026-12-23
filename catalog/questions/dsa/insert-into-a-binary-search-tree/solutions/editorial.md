## Walk down and attach a leaf

The new value must go in without moving any node. A tree has many empty spots where a new leaf could go. Most of them would break its order.

A tree of `n` nodes has `n + 1` empty spots. The plain way is to try each one and check whether the tree is still a search tree. Each check reads the whole tree, so that is O(n²) time. It also never asks what the values can tell us.

They tell us a lot. If the new value is smaller than a node, it belongs on that node's left. Every spot on the right is then wrong, however many there are. So one comparison rules out a whole side.

Start at the root and compare. Go left when the new value is smaller, and right when it is larger. When the child you need is missing, you have found the spot. Put a new leaf there and return the root.

The picture below runs this on the first example. The blank circles are the empty spots. Watch the crosses: three comparisons leave one spot out of seven.

<figure data-figure="walk-down"></figure>

### Why the order holds

The walk goes to one side of a node only after comparing the new value with that node. So the leaf ends up on the correct side of every node above it. No other node has moved, and no other node has the leaf below it. The tree is still a search tree.

The walk always ends. The new value is not in the tree, so each comparison picks a side, and each move goes one level down. Every other empty spot was crossed out by some comparison, so this spot is the only correct one.

### Two ways to lose the leaf

An empty tree has no root to compare with. The new node is the whole tree, so return it. The `empty-root` test catches code that reads the root's value first.

The other trap is making the leaf without storing it in its parent. It happens most in the recursive version, where each call returns the top of its subtree. The caller must store that in its left or right child. The picture below shows the calls when it doesn't.

<figure data-figure="lost-leaf"></figure>

A one-node tree already catches this. In `single-node-trap`, add 2 to a tree that holds only 4. The tree comes back with only 4. The loop avoids it by setting the parent's child directly.

### Cost

The walk visits at most one node on each level and does constant work there. That is O(h) time, where h is the height of the tree. A balanced tree has a height of about log n. A tree that is one long chain has height n, and then the walk may visit every node.

The loop keeps only the current node, so the space is O(1). The recursive version keeps one waiting call per level, which is O(h) space.
