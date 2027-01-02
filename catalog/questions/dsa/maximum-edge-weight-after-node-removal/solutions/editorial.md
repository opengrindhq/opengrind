## Write down every node's links

The heaviest edge in the graph may be one that disappears. So we can't pick the largest weight until we know which edges survive.

The direct way is to do what the question says. First give each node a list of its links. An edge between nodes 0 and 1 goes into both lists.

Then visit the nodes one by one. Skip the removed node, and skip any link that leads to it. Keep the largest weight among the links that remain.

The picture below walks the fourth example, where node 2 is removed. It draws all the lists as one grid. Row 0, column 1 holds the weight of the edge between nodes 0 and 1. Watch how the same weights turn up again in later rows.

<figure data-figure="every-node"></figure>

This is correct. An edge survives exactly when neither of its ends is the removed node, and we leave out both the node's list and the links to it.

With `n` nodes and `m` edges, it takes O(n + m) time. The lists hold every edge twice, so they take O(n + m) space. That is a lot to build for one number.

## Single pass skipping the removed node

Lists of links help when we need to move from node to node. Here we never do. Each edge already names both of its ends, so the edge alone tells us whether it is deleted.

It is tempting to compare only `from_nodes[i]` with the removed node. But an edge has no direction, and the removed node can be listed second. The picture below makes that mistake on the same example. Watch the edge of weight 9.

<figure data-figure="one-end"></figure>

So check both ends. If either one is the removed node, leave the edge out. Otherwise compare its weight with the best so far.

The picture below does this for each edge in turn. The deleted edges are crossed out, and the largest weight so far is green.

<figure data-figure="read-once"></figure>

### Why nothing is missed

Every edge is read once. Removing a node changes no weight, so each edge that stays is compared at its true weight. Each edge that goes is never compared at all. So the best at the end is the largest weight left.

The best starts at 0. If every edge is deleted, or there were none, it is still 0, which is what the question asks for. Weights are never negative, so starting at 0 can't hide a real answer.

Another tempting shortcut is to find the largest weight first, then check whether that edge is deleted. If it is, we still don't know the next largest. In the first example the heaviest edge, 7, goes with node 2, and the answer is 5.

### Cost

Each edge takes two comparisons and at most one update. That is O(m) time for `m` edges, however many nodes there are. Only the best weight is stored, so it is O(1) space.
