## Walk one level at a time

The answer has one node for each level, but the tree doesn't link the nodes of a level to each other. It only links a parent to its children.

It is tempting to follow left children from the root and report each one. But the left edge can end early, while the right side goes deeper. The picture below tries it on the fourth example, and two of the four values are missed.

<figure data-figure="left-edge"></figure>

So we need the first node of every level, wherever it sits. Every node below the root is a child of a node one level up. So one level, read left to right, is enough to build the next.

Keep the current level in a list, `level`, starting with the root. Its first node is the one furthest left, so add that value to `result`. Then gather the children of every node in `level`, left child before right, into `next_level`. Leave out missing children. That list becomes `level`, and we repeat until it is empty.

The picture below runs this on the same tree. Watch node 35. It is hidden behind 14, but the next level comes entirely from its children.

<figure data-figure="levels"></figure>

This is breadth-first search, or BFS: a walk that finishes one level before it starts the next.

### Cost

Each node joins one level and is read once, so the time is O(n) for n nodes. The lists hold at most two levels at once. So the extra space is O(w), where `w` is the number of nodes on the widest level. In a full tree the last level holds about half the nodes.

## Walk left before right, keeping the first node per depth

The first approach gathers whole levels, yet uses one node of each. We can walk the tree in an order that meets that one node first.

At every node, visit the whole left side before the right side. Then the nodes of any one level are met from left to right. So the first node met at each depth is the one you see.

The depth of a node is how many steps it is below the root. Pass it down with each call. `result` holds one value for each depth met so far, so a node is the first at its depth exactly when `depth == len(result)`. If so, add its value. If not, that depth already has a node further left.

The picture below runs this on the same tree. A node that fills its slot turns green, and a hidden node is crossed out. Watch 17: it fills depth 2, although it is under the hidden node 35.

<figure data-figure="left-first"></figure>

Going down one side fully before the other is called depth-first search, or DFS.

### Why it's correct

Take two nodes on the same level. Going up from both, their paths meet at some node, with one of the two on its left side and the other on its right. The walk finishes the left side first, so it meets the node further left first. No node is skipped, so every level gets its value.

The order of the two calls is the whole trick. Visiting the right child first gives the view from the right: on the tree `[1, 2, 3, null, null, 4]` it returns `[1, 3, 4]`, not `[1, 2, 4]`.

### Cost

Each node is visited once, with constant work, so the time is O(n). The calls still open are the path from the root to the current node. So the extra space is O(h), where `h` is the height of the tree. That is small for a bushy tree, but a single chain of n nodes needs n calls. The first approach is the reverse: cheap on a chain, and heavy on a wide tree.
