## Try every set of cuts

The size of a piece is easy to find. The `n` nodes are shared by `k` equal pieces, so each piece holds `n / k`. If `k` doesn't divide `n`, the answer is false. The hard part is choosing the edges: a cut that looks fine can spoil a piece somewhere else.

One cut turns one piece into two. So `k` pieces take exactly `k - 1` cuts. The simplest way is to try every set of `k - 1` edges and look at the pieces each one leaves.

The picture below does this for six nodes and `k = 3`. Watch which pairs fail, and why.

<figure data-figure="every-set"></figure>

This is correct, because no set is skipped. But 40 nodes and `k = 20` already give almost 69 billion sets. The time is O(C(n − 1, k − 1) × n), one walk over the tree for each set. The space is O(n).

## Decide each edge alone

In that picture, every pair with edge 0–1 failed. The other cut made no difference, because node 1 was already alone.

An edge is the only link between its two sides. Once it is cut, every piece lies on one side or the other. So whole pieces must fill each side, and its number of nodes must be a multiple of `n / k`. If it isn't, no other cut can repair it.

We need to count only one side. All `n` nodes are a multiple of `n / k`, so if one side is, the other is too.

The picture below asks this of all five edges. Watch edge 0–2: it has two pieces' worth of nodes past it, and it may still go.

<figure data-figure="each-edge"></figure>

Then count the edges that may go. The answer is true when there are exactly `k - 1`.

Each edge needs its own walk, over up to `n` nodes. That is O(n²) time and O(n) space. A path of 100,000 nodes takes about 5 billion steps.

## Count every part in one pass

Those walks count the same nodes again and again. In the picture, node 5 was counted for three different edges.

Hang the tree from node 0. Below each edge there is now a **subtree**: a node with everything under it. Its size is 1 for the node itself, plus the sizes of the subtrees just below. So if we take the nodes from the bottom up, each one can hand its count to its parent.

In the picture below, watch node 2. It is taken only after nodes 3 and 4 have added their counts.

<figure data-figure="one-pass"></figure>

To get that order, walk outward from node 0 and list each node when you take it. A node is always listed after its parent. Read the list backwards, and every node comes after all the nodes below it. This is a **depth-first search** that works out subtree sizes.

The next picture is the second example, where the count falls short.

<figure data-figure="too-few"></figure>

### Why it's correct

An edge whose lower part isn't a multiple of `n / k` can't be in any answer. So with fewer than `k - 1` good edges, the answer is false.

With `k - 1` good edges, cut them all. Each piece is then a multiple of `n / k`, minus smaller parts that are multiples too. So each of the `k` pieces holds at least `n / k` nodes. Together they hold `n`, so each has exactly `n / k`.

There can't be more than `k - 1` good edges. That would make more than `k` pieces of at least `n / k` nodes, which is more nodes than the tree has.

### Two near misses

- **Asking for exactly one piece below the edge.** On `nested-cut-trap`, node 1 has four nodes in its part, two pieces' worth. A check for exactly 2 skips that edge, counts one cut and returns false. The answer is true.
- **Counting node 0 as a cut.** Its count is always `n`, a multiple of `n / k`, but no edge is above it. On `pair-one-part` that finds one cut where `k = 1` needs none, so it returns false in place of true.

### Cost

The walk looks at each edge twice, and the pass back takes each node once. The time is O(n). The parents, the order and the sizes take O(n) space.

The walk keeps its own list of nodes to visit. A recursive one would go 100,000 calls deep on a long path and could run out of stack.
