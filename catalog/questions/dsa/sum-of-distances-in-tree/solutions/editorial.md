## Walk out from every node

The distances from one node are easy to add up. The hard part is that we need a total for all 30,000 nodes, and each total covers the whole tree.

The simplest way is one walk per node. Go outward from the start, nearest nodes first (breadth-first search), and add up the distances as you reach the nodes. In a tree there is only one path to each node, so every distance is right.

The picture below does this for the first example. Watch how each step fills one row, then compare the rows of two joined nodes.

<figure data-figure="every-start"></figure>

Each walk visits all `n` nodes, and there are `n` walks, so the time is O(n²). For 30,000 nodes that is 900 million visits. The space is O(n) for the neighbour lists and the current walk.

The waste is that every walk starts from nothing, although the row next to it is almost the same.

## Count each subtree, then move the totals to the children

Say we know the total for one node. When we cross an edge to its neighbour, every distance changes by exactly 1. The nodes on the neighbour's side get one step closer, and all the others get one step further.

The picture below crosses one edge of the fourth example. Watch the two colours, then the row of changes.

<figure data-figure="one-edge"></figure>

So we need just one full total, and the number of nodes beyond each edge. Then every other total takes one small sum. Moving the answer from one root to the next like this is called **rerooting**.

### First pass: from the bottom up

Hang the tree from node 0. Walk outward once to record each node's parent, its depth, and the order in which we reached the nodes.

A node together with everything below it is its **subtree**. That is exactly the far side of the edge above it. Going through the order backwards, each node adds its size to its parent. A node's children always come after it in the order, so its size is complete when its turn comes.

<figure data-figure="count-below"></figure>

### Second pass: from the root down

The depths are the distances from node 0, so their sum is node 0's total. Now go through the order forwards. When we cross from a parent to a child `u`, `size[u]` nodes get closer and `n - size[u]` get further:

`answer[u] = answer[parent] + (n - size[u]) - size[u]`

This is often written `answer[parent] + n - 2 * size[u]`. In the picture below, watch the total fall while most nodes lie ahead, and rise once they are behind.

<figure data-figure="reroot"></figure>

### Why it's correct

A path to a node on the child's side starts by crossing the edge, so starting past it saves one step. A path to any other node now has to cross it first, which adds one. There are no other nodes, so the sum is exact. Each parent's total is right before its children use it, all the way down from node 0.

### Two near misses

The parent's total must be ready first. Going through the nodes as 0, 1, 2 and so on breaks this, because a parent can have a larger number than its child. On `shuffled-path`, node 1 hangs from node 3. That order reads node 3's total while it is still 0, and gives node 1 a total of 3, not 10.

The other is a recursive walk, which needs one nested call for each level. With 30,000 nodes in one line, that can run out of stack: Python stops at about 1,000 calls by default. Our walk uses a list, so a deep tree is no problem.

### Cost

One walk, one pass back and one pass forward each touch every node once. The time is O(n). The neighbour lists, parents, depths, sizes and totals take O(n) space.
