## Search backwards from every node

Any set of starts could be the answer, and trying them all is hopeless. So ask a smaller question about one node: do we have to start at it?

We do only if no other node leads to it. To find out, follow the links backwards from the node, then backwards from each node we meet. If we meet any other node, a start that reaches that one reaches this one too. If we meet none, nothing else can reach it, so it must be a start.

The picture below does this for the fourth example. Watch how much of the graph the walks from 1 and 3 share.

<figure data-figure="walk-back"></figure>

This is correct, but each walk begins again from nothing. For `n` nodes and `m` links it is O(n · (n + m)) time. On one chain of 100,000 nodes, the walks meet about 5 billion nodes in total. Storing the links by the node they end at takes O(n + m) space.

## Count the links that point at each node

The walk back from a node does more than we need. If it meets anything at all, it does so on its first step, over a link that ends at the node. So one fact decides each node: does any link end there?

One pass over the links answers that for every node at once. Keep a count for each node, and add one to the node each link ends at.

<figure data-figure="count-links"></figure>

Then look at the counts. A node with a count of 0 is a start, and every other node is left out.

<figure data-figure="read-counts"></figure>

The number of links ending at a node is called its in-degree. The answer is every node whose in-degree is 0.

### Why these starts are enough

A node with a count of 0 can't be reached from anywhere else, so every valid set must contain it. None of our starts can be dropped.

They also reach everything. Take any node that was left out and walk backwards along a link, again and again. The graph has no loops, so the walk never repeats a node and must end. It can only end at a node with a count of 0, which is one of our starts. Following the same links forwards leads from that start to the node.

### Why the counts are needed

It is tempting to keep only a set of starts. For each link, put in the node it leaves and take out the node it ends at. The picture below shows this going wrong.

<figure data-figure="no-counts"></figure>

Taking a node out leaves no mark. When a later link leaves that node, the node goes into the set, though it should never be a start. A count never goes back down, so it can't forget.

The shortcut has a second fault: it only sees nodes named in a link. In `isolated-nodes`, node 2 has no links, and nothing else reaches it. The right answer is `[0, 2]`, so go through every node from `0` to `n - 1`.

### Cost

Each link is read once and each node is checked once. That is O(n + m) time. The counts take O(n) space.
