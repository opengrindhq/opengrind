## Insert each value into place

No node may move, so the only question is which value goes on which node. Trying every arrangement works, but even 10 nodes have more than 3 million of them.

A search tree already tells us the order. Read each node's left side first, then the node, then its right side. We call this the reading order. In a search tree smaller values are on the left and larger ones on the right, so the values read this way only rise.

So we need the nodes in reading order, and the values from smallest to largest.

The picture below reads the second example. A stack, a pile where the last node put on is the first taken off, holds nodes whose left side isn't read yet. Watch the row: it goes up and down.

<figure data-figure="reading-order"></figure>

The simplest way to order the values is to insert them one at a time. Each new value moves the larger ones one box right until it fits. The next picture does this with the same five values.

<figure data-figure="insert-each"></figure>

Then the values go back onto the nodes in reading order, first value to first node.

This is correct but slow. A new value may have to pass every value before it. For 100,000 nodes that can be about 5 billion moves. The time is O(n²), and the two lists take O(n) space.

## Use a fast sort, then write back

Only the sorting was slow. Reading the nodes and writing the values back touch each node once or twice. A library sort orders n values in O(n log n) time, about 1.7 million comparisons for 100,000 nodes.

The rest stays the same. In the picture below, watch the root: when its turn comes, its left side already holds smaller values, and only larger ones are left.

<figure data-figure="write-back"></figure>

Reading left side, node, right side is called an in-order traversal.

### Why it is always a search tree

Take any node. Its whole left side comes before it in reading order, so those nodes got smaller values. Its whole right side comes after it, so those got larger ones. That is the rule, and it holds at every node.

It is also the only answer. The values are distinct, and any search tree of this shape must rise in reading order.

### Orders that fail

The order of writing is what matters. Writing level by level, top row first, gives the root the smallest value. Then nothing smaller is left for its left side. The picture below breaks a good tree this way, on `bfs-trap`.

<figure data-figure="level-by-level"></figure>

Writing each node before its two sides fails for the same reason. The picture below shows it on `preorder-trap`.

<figure data-figure="node-before-sides"></figure>

### Cost

The sort takes O(n log n) time, and everything else takes O(n). The nodes, the values and the stack take O(n) space.

The tree can be one chain of 100,000 nodes. A recursive read would go that many calls deep and can overflow the call stack. Our own stack is an ordinary list, so it is safe. A single node needs no special case: it gets its own value back.
