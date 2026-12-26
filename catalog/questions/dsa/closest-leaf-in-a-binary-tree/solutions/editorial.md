## Search from each leaf

A tree links each node to its children only, so the easy search goes down from the target, the node holding `k`. But the nearest leaf may lie above the target and down the other side. The picture below tries it on the second example.

<figure data-figure="only-down"></figure>

So a search must be able to go up as well as down. Write down each node's neighbours: its children and its parent. Then every leaf is a candidate. From each leaf, walk the links until the target turns up, and count the edges. Keep the leaf with the fewest edges, and the smaller value on a tie.

<figure data-figure="each-leaf"></figure>

This is correct, because every leaf is measured. In a tree there is only one route between two nodes, so the count is the true distance.

### Cost

One walk can visit all `n` nodes, and about half the nodes can be leaves. So the time is O(n²), and the neighbour lists take O(n) space. With 1000 nodes that is under a million visits, which is fast enough. But the leaves furthest from the target take the longest walks, and a nearer leaf beats them.

## Parent links, then one ring after another

Start at the target instead, and the near nodes come first. That needs a way up, so visit every node once and write down the parent of each child in a map, `parent`.

<figure data-figure="parents"></figure>

Now each node has up to three links to follow: left child, right child and parent. Call the target the first ring, zero edges away. Its neighbours form the next ring, one edge away. Their unseen neighbours form the one after that. The set `seen` stops the search from stepping back onto a node it has reached. Without it, old nodes would come back and the rings could roughly double at every step.

The first ring that holds a leaf is the nearest, so the search can stop there. In the picture below, watch leaf 6: no step ever reaches it.

<figure data-figure="rings"></figure>

Finishing one ring before starting the next is called breadth-first search, or BFS.

### Why it's correct

A ring holds every node at one distance from the target. Any node one edge further out is linked to one of them, so the next ring misses nothing. When a ring holds the first leaf, all nearer nodes have been checked, and none was a leaf. Every later ring is further away.

The target can be a leaf itself. Then the first ring already holds the answer, `k`, as in the test `lone-node`.

Two leaves can share that ring, and then the smaller value wins. So look at the whole ring before returning. The version below returns the first leaf it meets, and fails the test `tie-order-trap`.

<figure data-figure="first-met"></figure>

### Cost

Writing down the parents visits each node once. The search adds each node to a ring at most once and follows at most three links from it. So the time is O(n), down from O(n²). The parent map, `seen` and the rings take O(n) space, the same as before.
