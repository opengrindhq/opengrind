## Walk the tree from every root

For one root the spread is easy to read off. The hard part is that there are up to 100,000 roots, and each one sees different paths.

The simplest way is one whole walk per root. Add up the prices on the way to each node, then take the largest sum minus the smallest.

The picture below does this for the first example. Watch the green cell in each row: it is the path that is just the root.

<figure data-figure="every-root"></figure>

Each walk visits all `n` nodes, and there are `n` walks, so the time is O(n²). For 100,000 nodes that is 10 billion visits. The space is O(n) for the neighbour lists and one walk.

One thing is worth keeping. Every price is at least 1, so the smallest sum is always the root alone. We never need to search for it.

## Two passes, one up and one down

The root's price is in both sums, so it cancels. The spread is the heaviest path from the root, **without the root's own price**. In other words, step from the root to a neighbour, and count only what comes after.

An edge can be stepped over in two directions. The picture below does both for one edge of the fourth example.

<figure data-figure="one-edge"></figure>

Hang the tree from node 0, and take the edge between a node `v` and its parent:

- `down[v]` is the best path that starts at `v` and stays below it. It is one candidate for the spread of a root at the parent.
- `up[v]` is the best path that starts at the parent and never enters `v`'s side. It is one candidate for the spread of a root at `v`.

Every root's best path starts by crossing some edge. A root's spread is the largest candidate over its own edges, so the answer is the largest `down` or `up` over all edges. Now we only need to fill in both quickly.

### First pass: from the bottom up

A path going down takes the node's price, then enters its best child: `down[v] = price[v] + best child's down`. Children go first, so their values are ready. Each node also remembers its **two** best children.

<figure data-figure="down-pass"></figure>

### Second pass: from the top down

Let `c` be a child of `u`. A path going up from `c` takes `u`'s price. From there it goes on up, or into another child of `u`, whichever is heavier:

`up[c] = price[u] + max(up[u], best other child's down)`

The best other child is usually `u`'s best child. When that is `c` itself, use the second best. Watch for that in the picture below, when `c` is 2 and then 3.

<figure data-figure="up-pass"></figure>

Moving from one root's answer to the next like this, instead of starting again, is called **rerooting**.

### Why it's correct

A path in a tree never turns back. So after crossing from `c` to `u`, the ways on are `u`'s parent and `u`'s other children, and nothing else. `up` takes the best of exactly those. Parents come before children in this pass, so `up[u]` is ready when `c` needs it.

### Three near misses

Fixing node 0 as the root misses most paths. On `root-zero-trap` it returns 9, but the root at node 2 gives 11.

Keeping only one best child is the other common slip. Then `up` can walk from `c` to `u` and straight back into `c`. On `example-4` that returns 26, not 17, by walking through nodes 2 and 3 twice.

Path sums are also large. 100,000 nodes at 100,000 each make 10 billion, which needs a 64-bit integer.

### Cost

One walk and two passes each touch every node and edge a constant number of times. The time is O(n). The neighbour lists and the values kept for each node take O(n) space.
