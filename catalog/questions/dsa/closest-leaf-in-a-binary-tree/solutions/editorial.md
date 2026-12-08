## Search from each leaf

Every leaf is a candidate. From a leaf, walk the tree's edges, going up or down, until the node holding `k` is reached. The number of edges walked is the distance. Keep the leaf with the smallest distance, and the smaller value when two leaves tie.

One walk from a leaf visits up to n nodes, and there can be about n leaves, so this takes O(n^2) time and O(n) space for the neighbour lists. At 1000 nodes that is about a million steps, which is fast enough, so this approach is correct at these limits even though it is not the best.

## Search outward from the target

Give every node a link to its parent. Start at the node holding `k` and search outward one ring at a time. Ring 0 is the target itself. Ring 1 holds its children and its parent. Ring 2 holds the nodes two edges away, and so on.

The first ring that contains a leaf is the nearest, because the rings are visited in order of distance. Every leaf on that ring is equally near, so return the smallest value there. No later ring can hold a nearer leaf, so stop there.

Walking through example 1, `root = [1, 3, 2, 4, null, null, null, 5]` with `k = 3`:

- Ring 0 is node 3. It has no leaf.
- Ring 1 is node 1 (its parent) and node 4 (its child). Neither is a leaf.
- Ring 2 is node 2 (a child of 1) and node 5 (a child of 4). Both are leaves. The smaller is 2.

The answer is 2.

Each node joins a ring once, so the search takes O(n) time, and the links and queue take O(n) space.
