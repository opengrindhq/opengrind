## Simulate the removals

Removing one node changes the tree. Its children get a new parent, so it seems that every removal could free a node, or block one.

The simplest way is to do exactly what the rule says. In each round, count the loyal children of every node. Scan the nodes in number order and stop at the first rebel with no loyal child. Remove it, and hand its children to its parent.

The picture below runs this on the fourth example. Watch the list of children beside the tree: when node 3 goes, node 5 becomes a child of node 4.

<figure data-figure="rounds"></figure>

This follows the rule step by step, so it is correct. But every round counts and scans the whole tree again. A line of 100,000 nodes, all rebels except the root, needs about 100,000 rounds. That is around 10 billion steps: O(n²) time, with O(n) space for the lists of children.

## Filter by loyal children

Do we need to look again after each removal? Only the number of loyal children decides whether a rebel can go. So follow that number.

Take any removal. The removed node was a rebel, so its parent loses a rebellious child. The removed node had no loyal child, so its parent gains only rebellious ones. **No node left in the tree ever gains or loses a loyal child.**

The picture below is the same run again, now with the count for every node. Each step fills one row. Compare the rows.

<figure data-figure="same-counts"></figure>

So the original tree already tells us who will go: every rebel with no loyal child. All of them can go from the start, and none is ever blocked. The rule always takes the smallest number first, so they leave in number order.

Two passes over the nodes are enough. In the first, each loyal node marks its parent.

<figure data-figure="mark-parents"></figure>

In the second, go through the nodes in number order and list every rebel without a mark. No child is ever moved.

<figure data-figure="take-rebels"></figure>

### Near misses

**Removing only nodes with no children.** A rebel whose children are all rebels can go too. On the fourth example this mistake returns `[2, 5]` and misses node 3.

**Looking further down than the children.** In the second example, node 1 has a loyal grandchild, node 3. That does not hold node 1 back, because its only child, node 2, is a rebel. When node 1 goes, only node 2 moves up.

**Listing nodes in the order a walk of the tree meets them.** A parent's number can be larger than its child's. Level by level, the fourth example gives `[3, 2, 5]`, but node 2 must go before node 3.

**Starting the first pass at node 0.** The root is loyal and its parent is -1. In Python, position -1 is the last item, so the last node gets a mark by mistake. The first example then returns `[3]` and misses node 5.

### Cost

Each pass reads every node once and does constant work for it. That is O(n) time. The marks and the answer take O(n) space.
