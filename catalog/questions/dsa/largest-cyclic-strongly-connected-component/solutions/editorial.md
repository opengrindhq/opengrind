## Tarjan's algorithm, iterative

Following an edge is easy. Knowing whether you can come back is hard, because the way back may pass through many other nodes.

The picture below sorts the first example into groups by hand.

<figure data-figure="there-and-back"></figure>

The direct way is to search from every node and note which nodes it reaches. Two nodes share a group when each reaches the other. That is correct, but each search may look at the whole graph. With 100,000 nodes and 200,000 edges, that is about 30 billion steps: O(n × (n + m)) time for `n` nodes and `m` edges.

### One walk instead

Two nodes that reach each other lie on cycles. A depth-first walk meets a cycle as an edge back to a node it reached earlier. So one walk can find every group.

Always go deeper before trying the next edge. Give each node a number when the walk first reaches it; the code calls it `index`. Put the node on a stack, the pile of nodes waiting for a group.

Each node also keeps a low. This is the smallest number in the pile that its part of the walk is known to have an edge back to. It starts as the node's own number, and falls in two ways:

- The node has an edge to a node still waiting. Take that node's number, if it is smaller.
- The walk goes on to a new node, and that node finishes. Take its low, if it is smaller.

When a node finishes, compare its low with its number. If the low is smaller, the node keeps waiting. If they are equal, it is the first node reached in its group. Take everything off the stack down to it: that is one group.

Watch the two rows in the picture below each time a group comes off.

<figure data-figure="one-walk"></figure>

### Why the group is exact

Say `v` finishes with its low equal to its number. The walk went from `v` to every node above it in the pile, so `v` reaches them all.

Each of those has a low smaller than its number, or it would have left already. So each leads back to an earlier node in the pile. Repeat that and you arrive at `v`. Nothing leads past `v`, because then its own low would be smaller.

### Skip the closed groups

An edge may lead to a node whose group has already closed. That group has no way back to any node still waiting, so its number must be ignored. The code checks `on_stack` for this. Without the check, the test `random-graph` returns 3 instead of 34,095.

### Count only the cyclic ones

Two nodes that reach each other always form a cycle. So a group of two or more counts at once. A group of one counts only if its node has an edge to itself. The picture below shows the third example.

<figure data-figure="edge-to-itself"></figure>

Skip this check and a graph with no cycle still gets an answer of 1. The next picture shows that mistake on the test `dag-singletons`.

<figure data-figure="size-alone"></figure>

### Cost

Each node goes on the stack once and comes off once. Each edge is looked at once, repeated edges included. That is O(n + m) time. The edge lists, the numbers and the stack take O(n + m) space.

The path of the walk can be 100,000 nodes long. A recursive version could overflow the call stack, so the code keeps the path in its own list, `work`.
