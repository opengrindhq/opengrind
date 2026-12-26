## Smallest product first

Many paths may lead to the destination, and neither the one with the fewest edges nor the lightest-looking one has to be the best.

### Try every path

The plain way is to walk every path that repeats no node, multiply its weights, and keep the smallest product. Going round a loop never helps, since no weight is below 1. This is correct, but the number of paths can double with every few nodes. A graph with 60 nodes may already have millions of paths. We need to drop most of them without looking.

### Three orders that go wrong

It is tempting to follow one simple rule. Each of these fails on a small graph.

Breadth-first search finds the path with the fewest edges. The picture below runs it on the test `hop-trap`. Watch the destination: its product is fixed at once, and a smaller one comes too late.

<figure data-figure="fewest"></figure>

Following the lightest edge from each node looks only one edge ahead. On `lightest-trap` it walks onto a heavy edge.

<figure data-figure="lightest"></figure>

The third is closer. It compares whole paths, but by the total of their weights. On `sum-trap`, 2 + 3 is less than 1 + 5, yet 2 × 3 is more than 1 × 5.

<figure data-figure="totals"></figure>

### Compare products, smallest first

Every weight is at least 1, so a path's product never drops as the path grows. Look at the products waiting at all unfinished nodes and take the smallest. No other path can grow into a smaller one there, so that node is finished. Then try its edges, which may write smaller products for other nodes.

A min-heap holds the waiting entries and hands back the smallest quickly. The picture below runs the first example. Watch node 3, the destination: it first gets 10, and we don't stop there.

<figure data-figure="finish"></figure>

This is Dijkstra's algorithm, with weights multiplied where it usually adds them.

### Why it is correct, and what breaks it

Take the smallest waiting product, for some node. Any other path to that node must pass through a waiting entry. That entry already has the same product or a larger one, and more edges can't shrink it. So the taken product is final. This holds for the destination too, so we return its product when it is taken.

Returning as soon as the destination first gets a product is the common mistake. On the first example that gives 10, not 6.

A node may have an old, larger entry still waiting after it is finished. When that entry comes out, skip it. The same check makes loops harmless, and several edges between the same two nodes need no special care: the smaller product wins. If the heap runs empty before the destination is taken, no path exists, so return -1.

Products grow fast. Ten weights of 9 already pass the largest 32-bit integer, so use 64-bit integers in C++ and Java.

### Cost

With n nodes and m edges, building the edge lists takes O(n + m). Each node's edges are tried once, so each edge adds at most one heap entry. Each push or take costs O(log m). That is O((n + m) log m) time. The edge lists, the products and the heap take O(n + m) space.
