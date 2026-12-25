## Walk from every node

Finding the longest cycle in a general graph is very hard, because a route can branch at every node. Here it can't. Each node has at most one arrow out, so once you pick a start, the whole walk is decided.

So walk from a node and number the steps from 0. Write down the step at which you reach each node. One of two things must happen:

- **The arrows run out.** The walk reaches -1, and there is no cycle ahead of this start.
- **A node comes up again.** The walk has closed a loop.

How long is that loop? The walk may have taken a few steps before it entered the loop, and those don't count. So take the step it is on now, and subtract the step at which it first reached this node.

The picture below walks from every node of the fourth example. In each row of the grid, the green cells are the loop and the blue ones are outside it.

<figure data-figure="every-start"></figure>

This is correct, because a walk from any node on a cycle finds that cycle. But look at the rows for starts 0, 1, 2, 4 and 5: they all go round the same loop.

With 100,000 nodes on one cycle, every start walks all of it. That is 10 billion steps, or O(n²) time. The recorded steps take O(n) space.

## Label each walk

Suppose two walks meet at a node. There is one arrow out, so from there on they take the same route. **The second walk can only find what the first one already found, so it can stop.**

To notice a meeting, give each walk a label: the number of the node it starts from. On every node, write two things: which walk reached it, and at which step. A walk goes on while the next node has no label. It then ends in one of three ways:

- **No arrow out.** There is no loop.
- **A node with another walk's label.** Any loop ahead was measured before, so add nothing.
- **A node with its own label.** This walk was here before, so it has closed a loop. Its length is the step now minus the step written on the node.

The picture below shows all three. Watch walk 1: its first arrow leads to a node that says walk 0.

<figure data-figure="label-walks"></figure>

A start that already has a label is skipped, for the same reason. The next picture goes through the starts in order, with the same grid as before.

<figure data-figure="each-once"></figure>

Each node now fills one cell. Marking nodes so that none is walked twice is called visited marking.

### Why nothing is missed

Every node gets a label in the end, so take any cycle and the first walk to reach it. No node on that cycle has a label yet. So the walk goes all the way round, comes back to its own label, and measures the cycle.

### Where near-misses break

- **Counting the way in.** On `tail-trap`, `edges = [1, 2, 3, 1]`, the walk from node 0 takes 4 steps. Node 0 is not on the loop, so the answer is 3.
- **Taking any labelled node for a loop.** On `joins-earlier-walk`, `edges = [1, 0, 3, 4, 5, 0]`, the walk from node 2 ends at node 0, which walk 0 labelled. Subtracting the steps there gives 4, but the only cycle has 2 edges.

### Cost

Each node is labelled once, and each start is looked at once, so the time is O(n). The two lists hold one entry for each node, so the space is O(n).
