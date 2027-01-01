## Spread out from each node

Two nodes can be far apart and still be connected, through a chain of nodes between them. So the distance between `a` and `b` doesn't answer a query.

But connected nodes form groups. Two nodes are connected exactly when they are in the same group. So we find the groups once, give each node its group number, and compare two numbers for each query.

To find a group, take a node that has none and open a new group for it. Measure its distance to every other node. Each node within the threshold that has no group joins, and waits for its own turn to be visited. When nobody is waiting, the group is complete. This is a graph search, where the links are found by measuring.

The picture below runs this on the fourth example. Each step visits one node, shades the stretch it can reach, and fills one row of the grid of distances.

<figure data-figure="spread"></figure>

It is correct, because every link of every node is looked at. But each node is measured against all the others. For 100,000 nodes that is 10 billion distances. The time is O(n² + q) for `q` queries, which is too slow. The space is O(n).

Most of those distances tell us nothing. In the grid above, 36 cells were filled to find three links.

## Sort by position and cut at big gaps

The nodes sit on a line, and that helps. List them from left to right and look at the gap between one node and the next.

If the gap is within the threshold, those two nodes are linked. If it is wider, could some other link jump over it? That link would have to cover the whole gap, so it is at least as long. It isn't allowed either. A wide gap cuts the line in two.

The picture below shows one wide gap, then a link that tries to cross it.

<figure data-figure="wide-gap"></figure>

So only the gaps between neighbours matter. Sort the nodes by position and walk the gaps from left to right. After a small gap, the node joins the group of the node before it. After a wide gap, it opens the next group.

In the picture below, watch each gap turn green or red on the line as the group is written under it. Five gaps do the work of the 36 distances.

<figure data-figure="walk"></figure>

Sort the node numbers, not the positions alone. The queries use node numbers, so each group must be stored under its node's own number.

Now each query reads two group numbers. Nodes 1 and 2 are 6 apart, twice the threshold, and the first answer is still true.

<figure data-figure="ask"></figure>

### Why nothing is missed

Take two nodes and the gaps between them. If every gap is small, they form a chain of links, and the walk gives them one group number. If one gap is wide, no link crosses it, and the group number goes up there. It never comes back down, so the two numbers differ.

Compare each node with the one just before it, not with the first node of its group. Measuring from the first node cuts a long chain short. On `rising-line`, nodes sit at 1, 2, 3, 4, 5 and 6 with threshold 1. That mistake says nodes 0 and 5 are not connected, but they are.

### Cost

Sorting takes O(n log n) time. The walk checks `n - 1` gaps, and each query takes constant time. In total that is O(n log n + q) time. The order and the group numbers take O(n) space.

You could also join neighbours with union-find, a structure that merges groups. It works, but on a line the groups come out in order, so a counter is enough.
