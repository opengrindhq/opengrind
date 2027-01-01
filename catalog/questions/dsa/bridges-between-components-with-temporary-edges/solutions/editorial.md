## Add the edge and count again

Adding an edge never makes a new bridge out of an old edge. It can only stop some edges from being bridges. The hard part is knowing which ones, for thousands of queries.

Start with the direct way. For each query, add the edge, find every bridge of the changed graph, and count the ones between `C` and `D`.

There is no need to compare paths. A bridge between `C` and `D` is the only way across, so every path between them must use it. Any other bridge leads to a part a simple path can't come back from. So any one path gives the count.

One depth-first walk finds the bridges. Number the nodes as they are reached. For each node, keep its low: the smallest number its part can get back to without the edge it was entered by. An edge down to a node is a bridge when that node's low is more than the number above it.

<figure data-figure="new-cycle"></figure>

Skip the edge you came in by using its place in the list, not its other end. When `A` and `B` already have an edge, the temporary one is a second way back. The test `example-2` is exactly that.

Each query walks the whole graph, so this takes O(q × (n + m)) time. At the limits that is about 200 million steps. The space is O(n + m).

## Shrink the groups and walk the tree

The picture above shows what a temporary edge does. It makes a cycle with the old way from `A` to `B`. Every bridge on that way is now on a cycle, so it stops being a bridge. No other edge changes.

So find the bridges only once, in the original graph. Then put nodes that stay together without a bridge in one group. In walk order, a node entered by a bridge starts a new group. Any other node joins the group of the node above it.

<figure data-figure="groups"></figure>

Now shrink each group into one node. Only bridges are left as lines, and they form a tree: a cycle of bridges can't exist. In a tree there is one way between two nodes. So mark the lines between `A` and `B`, then count the unmarked lines between `C` and `D`.

To walk between two nodes, climb from the deeper one until both stand on the same node.

<figure data-figure="group-tree"></figure>

Subtracting the whole `A` to `B` count is a trap. In the test `star-leaves` the added edge closes two bridges, and neither is on the way from `C` to `D`. The answer is 2, not 0.

Building the tree takes O(n + m) time and space. A query may still climb the whole tree. In the test `long-path` the tree is a line of 10,000 nodes, so the total is O(n + m + q × n).

## Bridge tree with lowest common ancestors

We don't need to know which bridges are shared, only how many. Call the number of bridges between two nodes their distance.

Look at the shared part of the two paths. The distances `A`–`B` and `C`–`D` both include it. Now swap ends: pair each end of one path with the end of the other path on its own side. Those two new paths never cross the shared part. So the two totals differ by exactly twice its length.

We don't know which way to pair them, so try both, `A`–`C` with `B`–`D` and `A`–`D` with `B`–`C`, and take the smaller total.

<figure data-figure="overlap"></figure>

If the paths share no bridge, swapping ends can't make the total smaller. The saving is then zero or less, and the overlap is 0. The third query shows this. Trying only one pairing fails on `example-4`: its first query needs one, its second the other.

### Distances without walking

Each query now needs six distances. Two nodes' paths up to the root join at their lowest common ancestor, the deepest node above both. So a distance is the two depths added, minus twice the depth where they meet.

To find that node fast, store where a jump of 1, 2, 4, 8 and so on lands from every node. A jump of 8 is two jumps of 4, so each size is filled in from the one before. Any climb is then a few jumps: 13 steps up is 8, then 4, then 1. This is called binary lifting.

First lift the deeper node until both are level. If they are now the same node, that is the answer. Otherwise try the jumps from largest to smallest, and take one only when the two nodes would land in different places. At the end they stand just below the meeting node.

### Cost

Finding bridges and groups takes O(n + m) time. The jumps take O(n log n) time and space. Each query makes six climbs of O(log n) steps. The total is O(m + n log n + q log n) time and O(m + n log n) space.
