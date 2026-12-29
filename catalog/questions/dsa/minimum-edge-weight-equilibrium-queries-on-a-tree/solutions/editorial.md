## Walk each path and count its weights

A query asks for the fewest changes, but it doesn't say which weight the path should end up with. Suppose we keep one weight. Every edge that already has it stays, and every other edge changes once. So the best weight to keep is the most common one:

changes = edges on the path − edges with the most common weight

That needs only a count of each weight on the path. The order of the edges doesn't matter.

To walk a path, pick node 0 as the root and store the parent of every node. Then let the two ends climb until they are on the same node. The deeper end always goes first, so neither climbs past the meeting place.

The picture below answers the three queries of the first example. Watch the tally: the weight to keep can change as more edges come in.

<figure data-figure="walk"></figure>

This is correct, but slow when the tree is deep. One path can have almost 10,000 edges, and there can be 20,000 queries. That is up to 200 million climbs, or O(n · q) time. The space is O(n).

## Count once from the root

Two queries often walk the same edges, and each walk counts them again. The tree never changes, so we can count before any query arrives.

We can't store the counts of every path, because there are about 50 million pairs of nodes. **But there are only `n` paths that end at the root, and any path can be built from those.**

### One row for each node

For each node, store how many edges of each weight lie between it and the root. A node's row is its parent's row with one edge added. The picture below fills the rows from the root down.

<figure data-figure="root-counts"></figure>

### Three rows make a path

Now take a query from `a` to `b`, and call the node where their two ways to the root meet the top. Add the rows of `a` and `b`. Every edge of the path is counted once. Every edge above the top is counted twice, and none of those is on the path.

The top's own row holds exactly those extra edges. So subtract it twice. The same sum on the depths gives the length of the path.

<figure data-figure="combine"></figure>

The two subtractions matter. In the first query above, the two ends hold four edges of weight 3 between them. Without the subtractions we would keep weight 3 and answer 1. The path has only two such edges, and the right answer is 2.

### Find the top quickly

One slow part is left: climbing to the top one edge at a time. Instead, store where each node lands after a jump of 1, 2, 4, 8 edges and so on. Each size is two jumps of the size before it.

First, bring the deeper end level with the other. If they are now the same node, that is the top. Otherwise try the jumps from the largest to the smallest, and take one only when the two ends land on different nodes.

<figure data-figure="meeting"></figure>

The top is called the lowest common ancestor, and these doubling jumps are called binary lifting.

### Why the jumps are safe

If both ends land on the same node, that node is the top or lies above it. We stay, so we never go too far. If they land on different nodes, both are still below the top, so that jump is safe. After the smallest jump, both ends are children of the top.

Skipping the check for equal nodes breaks this. On the test `alternating-chain`, node 1 is above node 4. Once level, both ends are on node 1. Without the check, the code returns the parent of 1, and that query gives 2 instead of 1.

### Cost

Filling the rows takes 26 steps for each node. The jumps need about log n rows of `n` entries, which is 14 rows for 10,000 nodes. A query makes at most two rounds of log n jumps, then looks at 26 weights.

That is O(26 · n + n log n + q · (log n + 26)) time and O(26 · n + n log n) space.
