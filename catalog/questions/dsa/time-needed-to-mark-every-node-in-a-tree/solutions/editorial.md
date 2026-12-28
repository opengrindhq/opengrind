## Walk out from every start

One start is easy. The hard part is that every node is a start, and each answer depends on the whole tree.

Take one start first. A tree has a single path between any two nodes, so the mark reaches each node along that path. Stepping into an odd node takes 1 time step, and stepping into an even node takes 2. So a node's mark time is the sum of these costs along its path. The start itself costs nothing.

The simplest solution walks out from every start, adds up the costs, and keeps the largest time. The picture below does this for the first example. Compare the last row with the others.

<figure data-figure="every-start"></figure>

This is correct, but each walk visits all `n` nodes and there are `n` walks. That is O(n²) time, about 10 billion visits for 100,000 nodes. The space is O(n).

The waste shows in the last step. Every walk that enters node 3 repeats what node 3's own walk does, apart from the side it came from.

## Two passes over the tree, down and then up

Hang the tree from node 0. Now every node has a parent above it, except node 0, and maybe children below it. From any start, the first step goes either down to a child or up to the parent. So the answer is the larger of two values:

- `down[v]`: the slowest mark among the nodes below `v`, starting from `v`.
- `up[v]`: the slowest mark among all the other nodes, starting from `v`.

Neighbours share most of their paths, so two passes can work out both values for every node.

### First pass: down, from the bottom up

From a parent `p`, going into child `v` costs `cost[v]`, and the slowest node below takes `down[v]` more. The parent keeps the largest of these sums over its children. Taking children before parents means `down[v]` is complete when `p` needs it.

<figure data-figure="slowest-below"></figure>

### Second pass: up, from the top down

A path going up from a child `c` must first enter its parent `u`, which costs `cost[u]`. From `u` it can go on up, which takes `up[u]`, or down into another child of `u`. We take the slower way.

It can't go back into `c`, because a path never turns back. So for each parent we keep its two best children. When `c` is the best one, we use the second.

In the picture below, watch the step for node 2. It is its parent's slowest child, so its own value is left out.

<figure data-figure="slowest-above"></figure>

### Put the two together

Marks spread both ways at the same time, so the answer is the larger value, not the sum.

<figure data-figure="both-ways"></figure>

Working out the answer for one root and then moving it to every other node like this is called **rerooting**.

### Why it's correct

Every other node is either below the start or not. `down` covers the first group and `up` covers the second, so no node is missed. Each path is also counted at its true cost, because the cost of a step depends only on the node it enters. The larger value is therefore the time of the last mark.

### Near misses

Forgetting to leave out `c`'s own side sends the path back where it came from. In `example-3`, node 1 would then go up to node 0 and straight back down. Its answer would be 7, not 4.

The cost comes from the node's number, not from how deep it sits below node 0. In `centre-two-star`, node 2 is one level down, but it is even and costs 2. Using the depth gives start 0 an answer of 3, not 4.

A recursive version needs one nested call for each level. A path of 100,000 nodes can overflow the call stack, so our code keeps the order in a list.

### Cost

Finding the order, the pass up and the pass down each look at every edge a fixed number of times. The time is O(n). The neighbour lists and the values for each node take O(n) space.
