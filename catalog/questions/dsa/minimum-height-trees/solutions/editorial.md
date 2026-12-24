## Measure every root

Any node can be the root, and nothing in the list of links says which one is best. The node with the most links looks tempting, but it may sit near one end of the tree.

So measure them all. The height for a root is the distance to its farthest node. A breadth-first search, which visits the nearest nodes first, reaches that node last. Run one search from each node, then keep every root with the smallest height.

The picture below does this on the first example. Each step fills one row of distances, and the largest one is the height. Two roots tie for the best.

<figure data-figure="every-root"></figure>

This is correct, because no root is skipped. But each search visits all `n` nodes, and there are `n` searches. That is O(n²) time: 400 million visits for 20,000 nodes, which is too slow. The space is O(n).

## Peel the leaves in layers

A leaf is a node with one link. In the picture above, every leaf's height is one more than its neighbour's. That holds in any tree of three or more nodes. A path from the leaf to any other node starts by stepping to its neighbour, so everything else is one link farther away.

So a leaf is never a best root, and we can remove all the leaves at once. That doesn't disturb the others. The farthest node from any root is a leaf, so each node left loses exactly 1 from its height. The order of the heights stays the same, and the best roots are still in the tree.

What is left is a smaller tree, with new leaves. Do it again.

The picture below runs this on a tree of ten nodes. Watch node 1. It has the most links, yet it is gone by the second round.

<figure data-figure="rounds"></figure>

Brute force would visit all ten nodes from each of ten roots. Here each node is removed at most once. This is the idea behind topological sorting: keep taking the nodes at the edge, and let that expose the next ones.

### When to stop

Stop when one or two nodes are left. One node is the only best root. Two nodes hang from each other, so their heights are equal and both are best. There are never more than two answers.

The next picture opens up the only round of the first example, which ends with two nodes. Removing a leaf takes one link off its neighbour. When the neighbour has exactly one link left, it joins the list for the next round.

<figure data-figure="one-round"></figure>

A tree of one or two nodes needs no rounds, so return all its nodes at the start.

### Two ways to go wrong

Finish the round before you check how many nodes are left. Suppose you take leaves one at a time and stop as soon as two remain. On a path of seven nodes, that stops halfway through the last round and returns `[3, 4]`. The answer is `[3]`.

Looping until one node is left fails too. On a path of four nodes, the two middle nodes are both leaves of each other. One more round removes both, and nothing is returned.

### Cost

Each node is removed at most once, and each link is taken away at most once. A tree has `n - 1` links, so the time is O(n). The sets of neighbours hold each link twice, so the space is O(n).
