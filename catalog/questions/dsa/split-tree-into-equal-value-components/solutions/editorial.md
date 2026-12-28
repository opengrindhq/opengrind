## Try each piece count, cutting from the leaves up

Every piece must be worth the same, but nobody tells you how much. And one cut changes the pieces on both of its sides.

The simplest way is to try every set of edges. Each edge is deleted or kept, so 20 edges already give about a million sets. With 20,000 nodes that can never finish.

### Only a few piece counts are possible

Deleting edges doesn't change the total of all the values. If we end with `pieces` equal pieces, each one is worth `total / pieces`. That has to be a whole number, so most counts fail at once.

Deleting one edge always adds one piece, so more pieces means more deleted edges. Start with the largest count, which is one piece per node. The first count that works is the best one.

In the picture below the values add up to 24. Watch which counts are thrown out by the division alone.

<figure data-figure="piece-counts"></figure>

### For one count, every cut is forced

Six pieces of 4 passed the division but still failed. To see why, hang the tree from node 0 and take the nodes from the bottom up. A node's **group** is the node and everything still joined below it. Compare its worth with what a piece must be worth:

- **Too little.** Cut off here, it would be a piece that is too small. So the edge above stays, and the group joins the node above.
- **Exactly enough.** Every value is at least 1, so joining anything more would be too much. Cut the edge above.
- **Too much.** Nothing below can be cut off to fix it, and joining more only adds. This count is impossible.

There is never a choice, so one pass over the tree settles one count. The picture below asks for 6 pieces, which fails at node 1. Then it asks for 4.

<figure data-figure="cut-from-leaves"></figure>

To get the order, walk out from node 0 and write each node down when you reach it. Read that list backwards, and every node comes after all the nodes below it. This is a **depth-first search** that adds up **subtree sums**.

### Why it's correct

Each cut was forced, so if a split into that many pieces exists, the pass finds it. If no group is ever worth too much, the last group, at node 0, must come out right as well. It is worth the total minus some whole pieces, so it is a whole number of pieces. It isn't zero and it isn't more than one, so it is exactly one.

### Stop when a group is worth too much

It is tempting to cut wherever a group is worth exactly enough, and trust the number of cuts. The picture below does that on `star-overshoot`. Watch what is left at node 0 on the last step.

<figure data-figure="forgets-the-top"></figure>

Two more slips are easy to make. A group that was cut off must add nothing to the node above: forget that, and `equal-pair` gives 0, not 1. And don't stop at the first count that fails the pass. On `two-branch-path`, 4 pieces fail but 2 work.

### Cost

One pass takes O(n) time. We make one for each piece count that divides the total. If there are d of those, the time is O(n × d). The total is at most 1,000,000, and no number that small has more than 240 divisors, so d is small.

The neighbour lists, the order and the worth of each group take O(n) space. The walk keeps its own list of nodes to visit, because a recursive one could go 20,000 calls deep on a long chain.
