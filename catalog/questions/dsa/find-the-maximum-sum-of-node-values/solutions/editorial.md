## Try every set of edge moves

We'd like to raise only the nodes that gain from XOR. But one move always changes two nodes, and the other one may lose.

Start with what a move can do. XOR with `k` twice gives the old value back, so using an edge twice undoes it. Each edge is then either used once or not used. The simplest way is to try every set of edges, work out the values, and keep the largest sum.

The picture below does this for the first example. Watch the blue nodes, the ones whose value changed.

<figure data-figure="every-set"></figure>

This is correct, because no set is skipped. But every extra edge doubles the rows. A tree of `n` nodes has `n - 1` edges, so this takes O(2^n × n) time, and O(n) space for the values. With 20,000 nodes it would never finish.

## Take the larger value everywhere, then repair one node

Look at the blue nodes in the rows above. There are none, two or four, never one or three. Yet every pair of nodes shows up, even two with no edge between them.

There is a reason for both:

- **The count is always even.** Each move switches two nodes. Switch two unchanged nodes and the count goes up by two. Switch two changed ones and it goes down by two. Switch one of each and it stays.
- **Any pair can be changed.** The tree has a path between any two nodes. Use every edge on it. Each node inside the path is switched twice, so it is back to its old value. Only the two ends change.

So we can change any set of nodes, as long as its size is even. The edges don't matter beyond that. The question becomes: which nodes should change?

If we could choose freely, each node would take the larger of its two values. When that changes an even number of nodes, we are done. When it changes an odd number, one node has to take its smaller value instead. That costs the gap between its two values, so pick the smallest gap.

The picture below runs this on five nodes with `k = 6`. Watch the count of changed nodes, then see which node the last step picks.

<figure data-figure="larger-then-repair"></figure>

### Why it's correct

Taking the larger value everywhere gives a total no choice can beat. If its count is odd, any allowed choice must differ from it at one node or more. Each difference loses that node's gap, so the loss is at least the smallest gap. We lose exactly that.

The repair may fall on a node that had not changed. In the picture, node 1 was better left alone, but changing it loses only 2. The same repair at any other node would lose 6. A solution that looks only at the nodes that gained returns 42 there, not 46.

### Cost

One pass over the values does constant work for each node, so this is O(n) time. It keeps a total, a count and the smallest gap, which is O(1) space. The total can pass what a 32-bit integer holds, so use a 64-bit one.
