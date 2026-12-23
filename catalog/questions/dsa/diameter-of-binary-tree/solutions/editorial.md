## Measure the bend at every node

The longest path can start and end anywhere, and it may not touch the root. So where do we look for it?

### Every path has a highest node

Every path has one node closest to the root: its highest node. The path climbs to it from one side and goes down the other. The picture below tints the longest path of the second example, then marks its highest node.

<figure data-figure="highest-node"></figure>

Now fix the highest node. The longest path there goes as deep as it can on both sides. How deep is a side? Its height is the number of nodes on the longest way down it. That is also the number of edges from our node to the bottom of that side, because each node on the way adds one edge.

So the longest path with a node on top has left height plus right height edges. We call that the node's bend. The answer is the largest bend of any node.

### Measure them all

The simplest way visits every node, measures the height of each side, and adds them. The picture below runs it on the same tree. Watch the table: each row shows the nodes walked to measure one node.

<figure data-figure="measured-again"></figure>

It is correct, because every path's highest node gets its turn. But the same nodes are walked again and again. Node 90 is walked for node 70, for node 50 and for node 20: once for each node above it.

So the time is O(n × h), where h is the height of the tree. In a bushy tree h is small. In a chain of 10,000 nodes it adds up to about 50 million walks, which is O(n²). The recursion takes O(h) space.

## Heights with a running best

Measuring node 50 needs the height of node 30's side. Measuring node 30 already looked at everything on that side. So let node 30 hand its height up when it finishes, and never walk below it again.

Each node then does three things:

1. Get a height from each child. An empty side counts 0.
2. Add the two. That is its bend, and the best keeps the largest one.
3. Hand up its own height: 1 plus the taller side.

A node needs both children's heights first, so children finish before their parent. This order is called post-order, and recursion gives it to us: the two calls come before the sum.

The picture below runs it. The number beside a node is what it handed up. Watch node 50: it adds the 2 and the 2 from its children.

<figure data-figure="heights-up"></figure>

The root's own bend is only 3. The answer is the best, 4, found at node 50.

### Why nothing is missed

Every path has a highest node, and every node's bend is checked. A bend uses the longest way down each side, so no path with that node on top is longer.

### The traps

The first is measuring only the root's bend. On `bend-below-root` that gives 3, but the answer is 4. The depth of the deepest leaf also gives 3 there, because it never lets a path bend.

The second is handing up the bend. A path that goes on to the parent can use only one side of a node. If node 50 handed up its bend plus one edge, 5, the root would count a path that forks.

The third is counting nodes. A path of five nodes has four edges, and `single-node` must give 0.

### Cost

Each node is handled once, with constant work, so the time is O(n). The recursion goes as deep as the tree, so the space is O(h). In a chain that is n calls deep.
