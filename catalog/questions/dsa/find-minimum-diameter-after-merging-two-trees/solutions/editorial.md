## Try every join and measure it

The new edge can go in `n × m` places. We don't know which place keeps the longest path short.

The picture below shows two of them on the second example. Watch what each edge does to the longest path.

<figure data-figure="two-joins"></figure>

The simplest way is to try them all. For each pair of nodes, build the larger tree, measure its diameter and keep the smallest.

It is correct, because no join is skipped. But each measurement visits all `n + m` nodes, so the time is O(n × m × (n + m)). The space is O(n + m) for the larger tree. With 100,000 nodes on each side there are 10 billion joins, which is far too slow.

The waste is in measuring the same two trees again and again. Only one edge changes.

## Farthest distance from every node

After a join, a path either stays inside one tree or goes over the new edge.

Paths inside a tree don't change. The longest ones are the two diameters, `d1` and `d2`, wherever the new edge goes.

A path over the new edge is longest when it runs to a farthest node on each side. Call the distance from a node to its farthest node its **reach** (the standard name is eccentricity). The longest path over the new edge is then the two reaches plus 1.

So each tree can be settled alone: join the node with the smallest reach in each. The answer is `max(d1, d2, reach1 + 1 + reach2)`.

The picture below measures every reach in the fourth example. Watch the last column: the ends of a tree reach far, and the middle reaches least.

<figure data-figure="reaches"></figure>

Each node needs a walk over its whole tree, so the time is O(n² + m²). The space is O(n + m). For 100,000 nodes that is still about 10 billion steps. Yet we use only one number from each table, its smallest reach.

## Diameters and the centre of each tree

The smallest reach follows from the diameter, so we don't need the table. It is half the diameter, rounded up. A node with that reach is called a **centre** of the tree.

The diameter takes two walks. Go outward from any node, nearest nodes first (breadth-first search). The last node found is an end of a longest path. Walk again from that end, and the farthest distance is the diameter.

The picture below does this on the first example, with two walks in each tree. Then it goes halfway along each longest path and joins the two middles.

<figure data-figure="two-walks"></figure>

### Why half, rounded up

Take a longest path of `d` edges. Any node is at least `d / 2` from one of its two ends, or the ends would be closer than `d`. Distances are integers, so no reach is below `d / 2` rounded up.

The middle of the path gets exactly that. A node farther away than that would make a longer path with one of the ends, and there is none.

### Why the first walk finds an end

Say the first walk starts at `s`, and `x` is the node of a longest path nearest to `s`. The node it finds is at least as far from `x` as both ends of that path are. So it can replace one of the ends, and the path is just as long.

One walk isn't enough. In the second example, node 0 is in the middle of the first tree. Its farthest node is only 2 away, but the diameter is 3.

### Two near misses

Rounding down fails on `one-edge-each`, where each tree is a single edge. Each end reaches 1, not 0, so the answer is 1 + 1 + 1 = 3. Rounding down gives 1.

Adding 1 to the larger diameter fails on `path-plus-single`, a path of five nodes and a single node. Joined at the middle, the path over the new edge has 2 + 1 + 0 = 3 edges. The five-node path still has 4, so the answer is 4, not 5.

### Cost

Each walk visits every node and edge of its tree once, and there are four walks. The time is O(n + m). The lists of neighbours, the distances and the order take O(n + m) space.
