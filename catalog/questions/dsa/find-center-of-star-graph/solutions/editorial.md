## Try each node as the center

The center can be any label, and it can be written at either end of an edge. So one edge alone doesn't show which end it is.

What sets the center apart is that every edge touches it. A star with `n` nodes has `n - 1` edges, one from the center to each other node. Those other nodes are called leaves, and only one edge touches each of them.

So take the nodes one at a time and count the edges that touch each. The picture below does this on the first example. Watch how many edges each node is tinted in.

<figure data-figure="test-each"></figure>

This is correct, because it tests the rule directly. But every node means reading all the edges again. With 100,000 nodes that can be about 10 billion edge reads, so the largest tests run out of time. It is O(n²) time and O(1) space.

## Count the edges at each node

One edge touches only two nodes, so reading it changes only two counts. That means one pass can fill in every node's count at once.

The picture below runs this on a star of six nodes. The counts are kept in a hash map, from each node to the number of edges read so far that touch it. Watch which count grows at every step.

<figure data-figure="count-ends"></figure>

The number of edges at a node is called its degree. The center has degree `n - 1`, which is at least 2. Every leaf has degree 1. So the largest count is always the center.

Each edge is read once, then each count once. That is O(n) time. The map holds one count for each node, so it is O(n) space.

## Find the end the first two edges share

The center is on every edge. So it is on the first edge, and that leaves just two nodes: the edge's two ends. It is on the second edge too. Only one of the two ends can be there, because each leaf has a single edge and it is already used.

So the node on both of the first two edges is the center. The picture below runs the same six-node star. Watch the bottom row: the first edge leaves two nodes, and comparing with the second leaves one.

<figure data-figure="two-edges"></figure>

The code checks whether `a`, the first end of the first edge, is on the second edge. If it is, the answer is `a`. If it isn't, `a` can't be the center, so the answer is `b`. The picture below shows that second case.

<figure data-figure="other-end"></figure>

### Where the shortcut goes wrong

The order inside an edge means nothing. Returning the first end of the first edge fails on the star just above: it gives 1, and the center is 3.

Comparing only first end with first end fails too. In `mixed-positions`, the first two edges are `[4, 1]` and `[3, 4]`. The first ends, 4 and 3, differ, so that version returns 1. The center is 4, written second in the second edge. Check `a` against both ends.

There is always a second edge to read, because `n` is at least 3.

### Cost

The code reads two edges and compares a few labels, however many nodes there are. That is O(1) time and O(1) space. It works only because the input is promised to be a star.
