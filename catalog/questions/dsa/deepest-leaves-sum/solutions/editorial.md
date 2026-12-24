## Walk the tree once per depth

Adding up the deepest leaves is easy once you know which ones they are. But a leaf can't tell you whether it is one of them. Some other branch may go deeper.

The simplest plan tries every depth. Walk the tree and add up the nodes at depth 0. Walk it again for depth 1, then depth 2. When a walk finds no node, the depth before it was the deepest, and its total is the answer.

The picture below runs this on the fourth example. Watch the orange nodes: each walk passes them again just to get lower.

<figure data-figure="walk-per-depth"></figure>

It is correct, but it repeats a lot of work. A chain of 10,000 nodes has 10,000 levels, so that is about 50 million node visits. The time is O(n · h), where `h` is the number of levels. The space is O(h), for the nodes waiting on the walk's stack.

## Sum each level, keep the last one

Every node at depth 3 is a child of a node at depth 2. So while we add up one level, we can collect the whole next level. No walk has to start again from the root.

Keep two lists. `level` holds the level being added, and `below` collects its children. The picture below adds one node at a time. Blue nodes are still to be added from `level`. Watch `below` fill up while `total` grows.

<figure data-figure="collect-below"></figure>

When the level is done, `below` becomes the new `level`, and a new `below` starts empty. The C++ and Java code keep both lists in one queue, a line where nodes leave at the front and join at the back. They count the level first, so they know where it ends. Walking a tree level by level like this is called breadth-first search, or BFS.

### Which total to return

We can't tell in advance which level is the deepest. So we add up every level, and start a new total each time. If the level has nodes below it, its total is dropped. If it has none, its total is the answer.

The picture below runs the same tree, one whole level per step. Watch node 8: it is a leaf, but its level is dropped.

<figure data-figure="last-total"></figure>

### Why it's correct

Each level collects all of its children, and those are exactly the next level. So no node is missed, and none is added twice.

The code never checks for a leaf. It doesn't need to. A node on the last level can't have a child, because the child would be on a deeper level. So every node there is a leaf, and they are all the deepest ones.

### Where it goes wrong

A tempting shortcut is to add every node that has no children. The picture below shows it on a tree whose leaves are at two depths.

<figure data-figure="every-leaf"></figure>

Returning only the last node reached fails too. On the tree `[1, 2, 3]` it returns 3, but both leaves count, so the answer is 5.

### Cost

Each node is collected once and added once, so the time is O(n).

The extra space is the two lists. They hold at most two neighbouring levels, so it is O(w), where `w` is the number of nodes on the widest level. In a full tree the last level holds about half the nodes, so in the worst case that is O(n).
