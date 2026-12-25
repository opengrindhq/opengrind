## Search every pair

A node's ancestors can be many links away, and no single entry in `edges` shows them.

The plain way is to search every pair. For each node `v` and every other node `u`, search forward along the links from `u`. If the search reaches `v`, then `u` is an ancestor of `v`. Trying `u` in ascending order leaves each list already sorted.

The picture below runs this on the first example. The grid has one cell for each pair, and each step fills one row. Watch node 2: node 0 reaches it without a direct link.

<figure data-figure="pair-searches"></figure>

It is correct, because no pair is skipped. But 1,000 nodes make about a million pairs, and each search may touch 1,000 nodes and 2,000 links. That is up to about 3 billion steps, or O(n² · (n + m)) time for `n` nodes and `m` links. The space is O(n + m) besides the answer.

The searches share nothing. Each one finds out again what earlier searches already saw.

## Sweep in topological order

Call the node at the start of a link the parent, and the node at its end the child. Any path into a node must arrive through one of its parents. So every ancestor is either a parent, or an ancestor of a parent.

That means a node needs no search. It only needs the complete sets of its parents. So we want an order where every node comes after all of its parents.

To build it, count the parents of each node, which is its in-degree. A node with an in-degree of zero can join the order at once. Then take the nodes of the order one by one, and lower the in-degree of each child. A child joins when its in-degree reaches zero.

The picture below builds the order for the third example.

<figure data-figure="parents-first"></figure>

An order like this is called a topological order, and this way of building it is Kahn's algorithm. With no cycles, some remaining node always has an in-degree of zero, so every node gets in.

Now sweep through that order. Each node passes its set to its children, and adds itself. Watch node 1: it learns about node 4 from node 2, though no link joins 4 to 1.

<figure data-figure="pass-on"></figure>

### Why nothing is missed

When a node's turn comes, all its parents have had theirs. Each one passed on a complete set and itself, so this node's set is complete too.

Sweeping in number order breaks this. In the third example, node 2 would pass on its set before node 4 had reached it. Node 1 would then never hear of node 4.

### Two paths to the same node

An ancestor may arrive through two parents. A plain list would hold it twice, but a set holds it once. The picture below runs the test `diamond-join`, where node 0 reaches node 3 by two paths.

<figure data-figure="two-paths"></figure>

Sets keep no useful order, so we sort each one at the end. The C++, Java and JavaScript code keeps a row of yes or no for each node instead. Reading a row from left to right gives its ancestors in ascending order.

### Cost

Each link passes on one set of at most `n` nodes. That is up to 2 million steps for 2,000 links, not billions. Writing out the lists takes up to n² more, so the time is O(n · (n + m)). Sorting the Python sets can add a log factor. The sets take O(n²) space.

The saving comes from not repeating work. The sweep is not the only way: one search from each node finds everything it reaches at once, with the same O(n · (n + m)) time.
