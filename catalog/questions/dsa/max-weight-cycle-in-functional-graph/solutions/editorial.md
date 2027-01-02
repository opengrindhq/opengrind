## Walk from every node

In a general graph, a route can branch at every node, and cycles are hard to list. Here it can't. Each node has one arrow out, so once you pick a start, the whole walk is decided.

So walk from a node and add up the weights. If the walk comes back to its start, that total is the weight of a cycle.

But some starts never come back. They only lead into a cycle, and the walk goes round it forever. A cycle has at most `n` edges, because it passes no node twice. So after `n` steps we can give up on a start.

The picture below walks from every node of the fourth example. Watch the two orange starts, 0 and 6.

<figure data-figure="every-start"></figure>

This is correct, because a walk from any node on a cycle goes round that cycle once. But look at the green rows: starts 1, 3 and 5 all add up the same cycle.

With 100,000 nodes on one cycle, every start walks all of it. That is 10 billion steps, or O(n²) time. Only a few numbers are stored, so the space is O(1).

## Mark each walk

Suppose two walks meet at a node. There is one arrow out, so from there on they take the same route. **The second walk can only find the cycle the first one already found, so it can stop.**

To notice a meeting, write two things on each node a walk passes. One is which walk it was, named after the node it started from. The other is the node's place on that walk's path, counted from 0.

A walk goes on while the next node has no mark. It then ends in one of two ways:

- **The next node has another walk's mark.** The cycle ahead was added up before, so stop.
- **The next node has this walk's own mark.** The walk has closed a cycle. It runs from that node's place to the end of the path, so add up the weights there.

The picture below shows both. Watch the third step: node 0, with its weight of 9, stays out of the total.

<figure data-figure="mark-walks"></figure>

A start that already has a mark is skipped, for the same reason. The next picture goes through the starts in order, with the same grid as before.

<figure data-figure="each-once"></figure>

Each node now fills one cell. Marking nodes so that none is walked twice is called visited marking. Giving each walk a different mark is often called colouring.

### Why nothing is missed

Every node gets a mark in the end, so take any cycle and the first walk to reach it. No node on that cycle has a mark yet. So the walk goes all the way round, comes back to its own mark, and adds up the cycle.

### Where near-misses break

- **Adding the way in.** On `target = [1, 2, 3, 4, 5, 3]` with `weight = [1, 1, 1, 1, 1, 9]`, the whole walk from node 0 adds up to 14. The cycle is only nodes 3, 4 and 5, worth 11.
- **Taking any marked node for a cycle.** On `target = [0, 0]` with `weight = [-7, -3]`, the walk from node 1 meets node 0, which walk 0 marked. Adding up that walk gives -3, but the only cycle is worth -7.
- **Starting the best at 0.** On that same input, 0 would beat the real answer. Start with no best at all, or with a value below any total.

### Cost

Each node is marked once and added up at most once, so the time is O(n). The marks, the places and the path hold at most one entry for each node, so the space is O(n).
