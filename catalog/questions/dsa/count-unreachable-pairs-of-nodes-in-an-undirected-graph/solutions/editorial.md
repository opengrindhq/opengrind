## Traverse from each node individually

Two nodes can be unreachable however many links the graph has. One missing link in the right place cuts the graph in two. So you can't judge a pair from its own two nodes.

What you can do is walk. Start at one node, follow every link, and mark each node you reach. If a node has no mark at the end, there is no path to it. So `n` minus the nodes reached is how many nodes the start misses.

Do that from every node and add up the misses. A pair like 0 and 2 is then found twice, once from 0 and once from 2. So halve the total.

The picture below runs this on the fourth example. Each start fills its own row of the grid. Watch rows 0, 1 and 4: they come out the same.

<figure data-figure="each-start"></figure>

It is correct, but it repeats itself. Each walk can cross all `n` nodes and `m` links, so the time is O(n(n + m)). On `large-connected-cycle`, 100,000 starts each reach 100,000 nodes: 10 billion visits. The links and the marks take O(n + m) space.

## Find connected component sizes

Rows 0, 1 and 4 matched for a reason. Those nodes can all reach each other, so they reach the same nodes and miss the same nodes. Such a group, with every node its members can reach, is called a connected component.

So one walk is enough for the whole group. If the group has `s` nodes, all `s` miss exactly the nodes outside it.

That leaves the double counting. Count each group only against the nodes no walk has reached yet. When a walk ends, take its `s` nodes off the number left, then add `s × left`.

The picture below runs this on the same example. Watch the grid: one step fills three rows at once. Each blue pair crosses out its mirror, the same pair seen from the other node.

<figure data-figure="each-group"></figure>

### The walk

The walk is a depth-first search with a stack. Take a node off the stack, add it to the group, and put its unmarked neighbors on. Mark a neighbor when it goes on, not when it comes off. Otherwise a loop of links can put one node on twice, and the group looks too big.

### Why nothing is missed

Take any unreachable pair. Its nodes are in two different groups, and one of those groups is found first. At that moment the other node is still left, so the pair is counted. When the second group is found, the first is no longer left, so the pair isn't counted again. Two nodes in one group are never counted, because the whole group comes off before the multiplication.

Two near misses break this:

- Multiplying by every node outside the group, `s × (n - s)`, counts each pair from both sides. On `all-isolated`, three nodes with no links, it gives 6. The answer is 3.
- Building the graph from `edges` alone leaves out the nodes with no links, from the walks and from the nodes left. On `trap-isolated-nodes`, four nodes and one link, it gives 0. The answer is 5.

### Cost

Each node goes on the stack once, and each link is looked at from its two ends. So the time is O(n + m). The neighbor lists, the marks and the stack take O(n + m) space.

The answer can be large. With 100,000 nodes and no links it is 4,999,950,000, which is too big for a 32-bit integer. Use a 64-bit one for the product as well as the total.
