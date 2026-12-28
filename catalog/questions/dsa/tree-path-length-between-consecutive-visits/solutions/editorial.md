## Climb to the meeting node

A leg of the walk goes up the tree, then down. Either part may be empty. The hard part is knowing where it turns, for up to 100,000 legs.

First walk out from the root once, noting each node's parent and its depth. The depth is the number of edges between the node and the root.

Now put a climber on each end of a leg. The deeper one climbs alone until both are equally deep. Then both climb together until they stand on the same node. That is the meeting node, where the leg turns. Every edge climbed is an edge of the leg.

The picture below counts the three legs of the fourth example this way.

<figure data-figure="climb"></figure>

This is correct, because in a tree there is only one shortest way between two nodes. But a leg costs as many steps as it has edges. On a chain of 100,000 nodes, walking from end to end 100,000 times takes about 10 billion steps. The time is O(n + total leg length), and the space is O(n).

## Depths and binary lifting

We don't have to count a leg edge by edge. **Its length follows from three depths: those of its two ends and of the meeting node.**

Take the paths from the root to both ends. They run together as far as the meeting node, then split. The leg is only the two parts after the split. So add the two depths, and take the shared part off both:

`leg = depth[cur] + depth[b] - 2 * depth[meet]`

The picture below measures the same three legs. Watch the second one, where the two paths split below the root. The purple node above the split is the shared part.

<figure data-figure="legs"></figure>

The meeting node is called the lowest common ancestor of the two ends. An ancestor of a node is any node on its path up to the root, and here the node itself counts too. What is left is to find it without climbing one edge at a time.

### Prepare the jumps

The tree never changes, so we can prepare longer climbs before the walk starts. For every node, store where it lands after 1 edge up, 2 edges, 4 edges and so on. A jump of 4 is two jumps of 2, so each row comes from the row above it.

<figure data-figure="doubling"></figure>

### Lift the deeper end

If one end is deeper by some gap, it must climb exactly that far. Any gap is a sum of different powers of two, and its binary digits say which ones. So the lift takes at most one jump of each size, in any order.

<figure data-figure="lift"></figure>

In the first and third legs the lifted node lands on the other end. That end is then the meeting node, and we are done.

### Climb together

Otherwise both ends must climb, equally far. We aim for the two nodes right under the meeting node. Try each jump size once, longest first:

- If both would land on the same node, the jump may go too high. Skip it.
- If they would land on different nodes, the meeting node is higher still. Both jump.

The picture below finds the meeting node of the second leg.

<figure data-figure="together"></figure>

### Why it's correct

Below the meeting node the two climbs are on different nodes. From the meeting node up, they are always on the same one. So a jump that lands on two nodes never passes the meeting node.

The distance still to climb is again a sum of different jump sizes. Trying them from the longest down takes exactly the ones in that sum. Both climbers end right under the meeting node, and one more edge reaches it.

Stopping at the first shared landing is the usual mistake. On the test `branching-lca`, the longest jump takes nodes 2 and 3 to the root, but they meet at node 1. That version returns 12, and the answer is 10.

### Cost

For `n` nodes there are about log n jump sizes, 17 for 100,000 nodes. Filling the rows takes O(n log n) time and space. Each of the `q` legs tries every size at most twice, so all legs take O(q log n). The total time is O((n + q) log n).

The total can reach almost 10 billion, so keep it in a 64-bit integer.
