## Settle the original nodes, then fill the chains

The new graph can be huge. With 10,000 edges and 10,000 new nodes on each, it has about 100 million nodes. Walking it node by node is too slow.

But a new node in the middle of a chain offers no choice. You can only go on or turn back. All the choices are at the original nodes, so those are the only ones we need to time.

### Time the original nodes

Crossing an edge with `cnt` new nodes takes `cnt + 1` steps. So treat the chain as one road of that length, and find the fewest steps from node 0 to each original node.

A road that looks direct may be the long way round. So keep the best count known for each node, and call a node waiting until its count is final. The waiting node with the smallest count is final. Any other way into it passes through another waiting node, which is already at least as far. Settle that node, try its edges, and pick again. This is Dijkstra's algorithm.

The picture below runs the fourth example, where the limit is 5 steps. Watch node 2: it gets 8 over the direct edge, then 4 through node 1.

<figure data-figure="settle"></figure>

### Fill each chain from its two ends

Now the new nodes can be counted without visiting them. The only ways into a chain are its two ends. If you reach an end with some steps left, you can walk that many new nodes into the chain.

So each edge needs two subtractions: the limit minus the steps to `u`, and the limit minus the steps to `v`. Neither goes below 0. Add the two amounts, but never count more than `cnt`.

The picture below continues the same run. Watch the second row, filled from both sides with a gap left between. Then watch the third row, where the two sides meet.

<figure data-figure="fill"></figure>

### Why it is correct

The shortest way to a new node enters its chain at one end, having taken the fewest steps to that end. So the new nodes within the limit are exactly the ones the two ends reach. Those form a stretch from each side. If the stretches overlap, they cover the whole chain, and the count is `cnt`. If they don't, the sum is right.

Two slips are common:

- Filling a chain only from the end nearer to node 0. On the test `both-ends-reach`, the chain has 10 new nodes and each end reaches 4 of them. Counting one end gives 7 in all, and the answer is 11.
- Letting the steps left go below 0. An end past the limit would then take away nodes that the other end reached.

### Cost

Each round scans all `n` nodes to find the smallest count, so settling them takes O(n²). Each of the `E` edges is tried from both ends and filled once, for O(E). That makes O(n² + E) time. The lists of edges and the counts take O(n + E) space.

With 3,000 nodes, the scans read about 9 million counts. Most of those reads find nothing new.

## Let a heap find the nearest node

The scan rereads every count just to find the smallest one. A min-heap keeps its smallest entry in front, so it can hand that over without a scan.

Each time a node's count falls, push the new count and the node onto the heap. A count can fall more than once, so an old entry may still be in there. When an entry comes out higher than its node's count, it is out of date. Skip it.

The picture below runs the same example. Watch the entry 8 for node 2: it goes in first, comes out last, and is skipped.

<figure data-figure="heap"></figure>

The nodes are settled in the same order, with the same counts. The chains are then filled exactly as before.

### Cost

Each edge pushes at most two entries, one from each end. A push or a pop costs O(log n), so this is O((n + E) log n) time. The heap, the lists of edges and the counts take O(n + E) space.

The heap wins here because the graph is sparse: 3,000 nodes with at most 10,000 edges. When almost every pair of nodes is joined, the plain scan does as well.
