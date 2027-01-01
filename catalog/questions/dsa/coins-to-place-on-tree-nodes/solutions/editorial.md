## Sort every subtree

Each node needs the best three costs somewhere below it. Two things make that hard. Negative costs can help, and a node near the root has a lot below it.

Start with one subtree. A product of three costs is positive in only two cases:

- No cost is negative. Then the three largest costs are best.
- Exactly two are negative. Then take the two smallest costs, the ones furthest below zero, and the largest cost.

So two products are enough to compare. If both are negative, every triple is, and the node gets 0 coins.

The links don't say which end is the parent. One walk from node 0 finds out. Then, for each node, collect its subtree, sort it by cost and read the two products.

The picture below runs this on the first example. Watch the green costs: the root wins with its three largest, and node 1 with a negative pair.

<figure data-figure="sort-each"></figure>

This is correct, but the same nodes are sorted again for every node above them. On a chain of 20,000 nodes, the subtrees add up to about 200 million nodes. That is O(n² log n) time, and O(n) space.

## Keep the best three and worst two per subtree

The two products only ever read five costs: the three largest and the two smallest. So a node can hand just those five nodes up to its parent, and the rest of its subtree can be forgotten.

Each node gathers itself and what its children hand up. It sorts that short list and keeps the two smallest and the three largest. With five or fewer, it keeps them all.

The children must finish first. The walk from the root lists every parent before its children, so reading that list backwards gives the right order. Working from the children up is called a post-order traversal.

In the picture below, watch the crossed-out nodes. Node 4 is left behind at node 1, and the root never sees it.

<figure data-figure="keep-five"></figure>

Each node also adds up its subtree size. With that and the kept costs, every answer is two products away. The picture below reads them.

<figure data-figure="read-coins"></figure>

### Why nothing is missed

Take a node that was left behind. Its subtree has two nodes that cost no more and three others that cost no less. All five are in every subtree above it too. So it can always be swapped for one of them, and no best triple needs it.

Keep nodes, not only costs. In a subtree of two or three nodes, the same node is among the smallest and the largest. Gather them in a set, or the parent counts that node twice. On the first example, that mistake gives node 3 150 coins instead of 0.

The two smallest must be handed up as well. Hand up only the three largest, and on the chain with costs 1, 5, -4, -6 and 2, node 0 gets just 10 coins instead of 120.

One more trap is size. A product can reach 10¹², so it needs a 64-bit integer.

### Cost

Each node is handed up at most once for each child, five nodes at a time, so all the lists together hold at most about 6n nodes. Sorting them takes O(n log n) time at worst, when one node has almost every other as a child. The links, the walk's order and the kept nodes take O(n) space.
