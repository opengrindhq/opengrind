## Try every start

We choose the start, and we can collect a coin from two edges away. So it is not clear which vertices the walk has to step onto.

Fix a start and look outward from it. Before stepping onto a vertex, ask how far past it the farthest coin is. If that coin is on the vertex, or one edge past it, we can already collect it from where we stand. If it is two or more edges past, we must step on.

Each vertex we step onto costs one edge out and the same edge back. So the walk from this start costs twice the number of those vertices. Do this for every start and keep the smallest.

The picture below uses a path of six vertices with a coin at each end. Watch which starts turn green.

<figure data-figure="every-start"></figure>

It is correct, because it measures the cheapest walk from each start. But each start looks at the whole tree, and there can be 30,000 starts. That is about 900 million visits: O(n²) time, with O(n) space.

The finished table shows a way out. Starts 2 and 3 tie, and they are the two ends of one short stretch. Starting outside it only adds the trip to get there. So we don't need a start. We need the part of the tree that every walk must cover.

## Trim the leaves, then two more layers

We find that part by removing everything else. First, a leaf without a coin is useless: it holds nothing, and it leads nowhere. Take it off. Its neighbour may become a leaf without a coin, so that goes too.

The picture below does this on the fourth example. Watch vertex 3, which becomes a leaf only after 8 is gone.

<figure data-figure="trim"></figure>

Now every leaf holds a coin. It is tempting to stop here and walk every edge that is left. On this tree that gives 12, but the answer is 4.

The walk doesn't have to reach a leaf to collect its coin. It can stop two edges short. So **two more layers of leaves can go**, one whole layer at a time.

<figure data-figure="two-layers"></figure>

Three vertices are left, joined by two edges. The walk goes along both and back, for 4.

### Why it's correct

**Enough.** Every coin we took off hangs at most two edges from a vertex that is left. So a walk over what is left collects them all.

**Needed.** Take any edge that is left. On each side of it lies a coin that is three or more edges from the other side. So the walk must be on both sides at some time, and it returns to its start. That crosses the edge at least twice. Going around what is left, out and back, crosses each edge exactly twice.

Count the layers with care. Removing only one layer gives 6 on `short-ends-trap`, where the answer is 2. Removing three gives 0.

When the coins are close together, the two layers can remove everything. Then no edge is left and the answer is 0. The number of vertices left, minus one, would then be −1, so the code never lets it fall below 0. The test `pair-both-coins` checks this.

### Cost

Each vertex is taken off at most once. Each edge is looked at a fixed number of times, from its two ends. That is O(n) time. The lists of neighbours, the counts and the waiting leaves take O(n) space.

Repeatedly removing the vertices with one edge left is the same idea as a topological sort, used on a tree.
