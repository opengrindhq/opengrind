## Walk the whole tree once per depth

A tree links each parent to its children, not each node to the others at its depth. In the first example, nodes 2 and 9 sit side by side at depth 1, but nothing links one to the other.

The simplest plan asks for one depth at a time. To collect depth 0, walk the whole tree from the root, noting how deep each node is, and keep the values at depth 0. Then walk it again for depth 1, and so on. Stop at the first depth that has no nodes.

The walk uses a stack, a list we add to and take from at the same end. It pushes a node's right child before its left one, so the left child comes off first. Values at one depth then come out left to right.

The picture below runs this on the first example. Each step is one whole walk. Every node it looked at is tinted, and the group it kept joins the table.

<figure data-figure="depth-scan"></figure>

It is correct, because every walk sees every node. But it walks the whole tree once for every depth, and once more to find the end. A chain of 2000 nodes has 2000 depths, so it makes about 4 million node visits to report 2000 values. That is O(n × h) time, where `h` is the height, and O(h) space for the stack.

## Build each depth from the one before

Every node below the root is a child of a node one depth up. So the nodes of one depth are all we need to find the next depth.

Keep the current depth in a list, `level`, starting with the root. Read it left to right and write its values as one group. As you read each node, add its left child and then its right child to a new list, `next_level`. When the depth is done, `next_level` holds the next depth, and it becomes `level`. Stop when it comes out empty.

Why is `next_level` in left-to-right order? The parents are read left to right, and each adds its left child before its right one. Every child of node 2 sits left of every child of node 9, so it is added first.

The picture below runs this on the same tree. Orange nodes wait in `next_level` to be read, and blue ones have been read. Watch the second step: node 2 adds 5, then node 9 adds 1, so `next_level` reads 5, 1. That is the order the third group needs, with no sorting.

<figure data-figure="level-queue"></figure>

Walking a tree one depth at a time like this is called breadth-first search, or BFS. It is often written with one queue of nodes. Keeping each depth in its own list makes the groups easy to cut.

### Why nothing is missed

The root starts in `level`. Every other node has a parent one depth up, so it lands in `next_level` when its parent is read. So each node joins exactly one group, the one for its own depth, and the groups come out top to bottom.

Two near-misses break this. Adding the right child first reverses every group. A depth-first walk that visits right children first fails the same way: on the tree 10, 20, 30, 40, 50, 60, 70, it gives `[30, 20]` for the second group, not `[20, 30]`. Following only left children drops every right child. On the tree 1, with 2 on its right and 3 on the right of 2, it returns one group instead of three.

### Cost

Each node is added to `next_level` once and read once, so the time is O(n). The lists hold at most two depths at once, so the extra space is O(w), where `w` is the widest depth. In a full tree the last depth holds about half the nodes, so `w` can be close to n / 2.
