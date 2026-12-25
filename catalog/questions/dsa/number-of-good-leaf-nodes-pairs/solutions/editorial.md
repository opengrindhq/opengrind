## Convert to graph and breadth-first search

Two leaves can be close together, yet no child link leads from one to the other. The path has to climb first, and a node doesn't know its parent.

So write down the neighbours of every node: its parent and its children. The tree is now a graph we can walk in any direction. From each leaf, walk outward one link at a time, stop after `distance` links, and count the other leaves reached. This walk is a breadth-first search, or BFS.

The picture below walks the last example, where `distance` is 3. Watch the total: each pair goes into it twice.

<figure data-figure="from-each-leaf"></figure>

The walk from 80 finds 90, and the walk from 90 finds 80. So we halve the total at the end.

This is correct, because a tree has only one path between two nodes. The first time a walk reaches a leaf, it has used that path.

A walk may pass every node, and there is one walk for each leaf. That is O(n²) time in the worst case, for `n` nodes. The neighbour lists take O(n) space. The waste is easy to see: neighbouring leaves walk the same nodes again and again.

## Post-order depth-first search

Look at one path instead of one leaf. It climbs from the first leaf, turns once, and goes down to the second.

<figure data-figure="turning-node"></figure>

The node where it turns is the lowest common ancestor of the two leaves: the lowest node that has both below it. The length of the path is one leaf's distance to that node plus the other's.

So a node doesn't need to know which leaves are below it, only how far away they are. Each node gets a list of distances from its left child and one from its right. It adds each left distance to each right one, and counts the sums that are at most `distance`. Then it adds 1 to every distance, for the link to its parent, and hands the list up.

A node needs both lists before it can work, so children go first. That order is called post-order.

The picture below runs this on the same tree. Under each node's name in the row is the list it hands up. Watch what happens to leaves 80 and 90 at node 30.

<figure data-figure="hand-up"></figure>

### Why nothing is missed

Every pair turns at exactly one node. There, one leaf is on the left and the other on the right, so the pair can be compared there and nowhere else.

Dropping a leaf is safe too. Once its distance to the parent reaches the limit, any leaf on the other side adds at least 1. The sum is over the limit there, and higher up it only grows.

Two mistakes are common. Counting only sums below the limit misses `exact-distance-trap`: its one pair has length 2 and the limit is 2, so the answer is 1, not 0. Counting only leaves with the same parent misses `cousin-leaves-trap`, where the two leaves meet at the root.

### Cost

Each pair of leaves is compared at most once, at the node where its path turns. With up to `n` leaves, that is O(n²) time in the worst case. The bound is the same as before, but no part of the tree is walked twice.

The lists waiting to be used hold each leaf at most once, and the calls go as deep as the tree. That is O(n) space.

The lists can also be shortened. All distances are below `distance`, so a node can keep a count for each distance instead of one entry for each leaf. Two sets of counts combine in O(distance²) steps, so the whole tree takes O(n · distance²).
