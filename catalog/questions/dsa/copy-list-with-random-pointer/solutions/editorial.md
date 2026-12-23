## Find each random target by walking the list

Copying the values and the next links is easy. The random links are the hard part. A node's random link leads to an original node, and we need that node's copy.

One way is to use positions. Make the copies in list order, and keep the originals in one list and the copies in another. The copy at each position then belongs to the original at that position. The next links are simple: each copy links to the one after it.

For a random link, walk the original list from the head until you reach the node it goes to. The position where you stop is also the position of the copy you need.

The picture below does this on the first example. The orange boxes in the list are the nodes each walk looks at.

<figure data-figure="find-target"></figure>

Compare nodes in the walk, not values. Two different nodes can hold the same value.

A walk can pass all n nodes, and there can be one walk for each node. That is O(n²) time, at most a million comparisons for 1000 nodes. The two lists take O(n) space.

It is correct, and fast enough here. But every walk starts again from the head, to answer the same question: where is this node's copy?

## Copies in a lookup table

A table can answer that question in one step. Use the original node as the key and its copy as the value. In code this is a hash map.

A copy must be in the table before we can look it up. A random link can go ahead, to a node we have not reached yet. So go through the list twice:

1. **Make the copies.** For each node, make a copy with the same value and store it in the table. Set no links.
2. **Set the links.** For each node, look up the copies of its next node and its random node, and link its own copy to those two.

An empty link leads to no node, so the table needs an entry for that too. Between the passes, the code stores "empty" as the copy of "empty". The lookups then need no special case.

The picture below runs both passes. The copied list is drawn from its head, so a copy joins it only when a next link reaches it. Until then, the copy is in the table.

<figure data-figure="two-passes"></figure>

### Why it is right

The first pass makes exactly one copy of each node. When the second pass starts, every node a link can go to has its copy in the table. Each link of a copy comes out of the table, and the table gives back only copies. So no link leads to the original list.

### The traps

The key must be the node, not its value. On the test `same-values-trap`, four nodes all hold 2. A table keyed by value keeps one entry for all four, and each new copy replaces the last. The picture below shows where the random links then go.

<figure data-figure="same-key"></figure>

The other trap is the empty random link. If the table has no entry for it, and the code doesn't check, the lookup can fail. On `all-null`, where no node has a random link, the Python lookup fails at the first node.

### The cost

Each pass visits every node once, and each visit does a fixed number of lookups. A lookup in a hash map takes constant time on average, so the time is O(n). The table holds an entry for every node, which is O(n) space.
