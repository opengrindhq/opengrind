## Search the tree for each partner

Two nodes that add up to `k` can be anywhere in the tree. They need not be parent and child, or even on the same side.

But once you pick one node, you know what the other must hold: `k` minus the first value. Call that value its partner. The tree is a search tree, so we can look for the partner from the root. Go left when the partner is smaller than the node, and right when it is larger.

One case needs care. When `k` is twice a node's value, the partner is that same value. All values are different, so no other node holds it. Skip the search.

The picture below runs this on the second example, where no pair exists. Watch the blue nodes. Four different searches go down the same path.

<figure data-figure="search-again"></figure>

If a search does find its partner, that is a pair, and we return true at once.

Each search takes at most `h` comparisons, where `h` is the height of the tree. There is one for each of the `n` nodes, so this is O(n × h) time. A balanced tree is low, and that is quick. But 10,000 nodes in one long chain can take tens of millions of comparisons. The nodes still to visit take O(h) space.

## Walk the tree and remember the values

Every search starts over and learns nothing from the ones before it. Yet by then we have already visited many of the nodes. We only need to know whether one of them held the partner.

So keep the visited values in a hash set, which answers "is this value here?" in constant time on average. At each node, ask the set for the partner. If it is there, return true. If not, add the node's own value and move on.

The picture below runs this on the first example, with `k = 22`. Watch 10. It asks for 12 too early and doesn't find it. Later 12 is visited, asks for 10, and finds it.

<figure data-figure="ask-the-set"></figure>

### Why no pair is missed

Any two nodes are visited one after the other. When the second one asks, the first is already in the set. So each pair is checked once, by its later node, in whatever order the walk goes.

The picture below shows this on the tree from the searches. Each question crosses out a whole column of pairs. When the walk ends, no pair is left.

<figure data-figure="every-pair-settled"></figure>

### Ask first, then add

The order of those two lines matters. Suppose we add a node's value before asking. When `k` is twice that value, the node finds itself.

The `single-node-double` test catches this. The tree holds only 3, and `k` is 6. There is no second node, so the answer is false.

### Cost

Each node is visited once, with one question to the set and one value added. That is O(n) time on average, whatever the shape of the tree. The set can hold every value, so the space is O(n).

This walk never uses the order of the tree, so it works on any binary tree with different values.
