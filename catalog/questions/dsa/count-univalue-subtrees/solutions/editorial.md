## Test every subtree on its own

Any node can be the top of a subtree. A subtree can be large, and one different value at the very bottom spoils it.

The simplest way is to check each one from its top. Read the nodes under it and stop at the first that holds another value. If none does, count the subtree.

The picture below does this on the first example. Watch the columns of the grid fill up.

<figure data-figure="each-subtree"></figure>

It is correct, because every subtree gets its own check. But D is read three times: for A, for B and for itself. The tree has 6 nodes and the checks read 13.

A node can be read once for every node above it, and once for itself. On a chain of n equal values that adds up to about n²/2 reads, so the time is O(n²). For 1000 nodes that is about 500,000 reads, which still runs quickly. The space is O(h), where h is the tree's height, for the calls in progress.

## Answer from the leaves up

B's check already found that B, D and E all match. A's check reads them again. We want A to use what B found out.

### Comparing with the children is not enough

The tempting shortcut is to compare each node with its children and nothing else. The picture below runs it on `grandchild-differs`. Watch what happens at B.

<figure data-figure="one-level"></figure>

It returns 3, but the answer is 1. B matches its child C, yet C has a different value below it. B needs to hear about that.

### Let each child report

So each child hands up one word: true if its whole subtree holds one value, false if not. A node's subtree is uni-value when both of these hold:

1. Each side handed up true. An empty side counts as true.
2. Each child that exists holds the node's own value.

If a side holds one value all through, its top node speaks for all of it. One comparison with the child then covers every node on that side.

The picture below runs this on the first example. Each true adds one to the count.

<figure data-figure="hand-up"></figure>

Deciding both children before their parent is called post-order. The recursive function calls itself on the left, then the right, and only then decides.

### Why it is correct

Suppose both conditions hold. Then every node on each side equals the child, and the child equals the node, so all values match. If one fails, some value below differs from another, so the subtree is mixed.

A false also travels up, because a mixed piece spoils every subtree that contains it. Here is the same pass on the chain that fooled the shortcut.

<figure data-figure="false-climbs"></figure>

### The trap

Call both sides before combining their answers. Writing `is_univalue(node.left) and is_univalue(node.right)` skips the right side whenever the left is false, and nothing in it gets counted. On `ascending-leaves` that returns 2, but the answer is 4.

### Cost

**Time** is O(n). Each node decides once, with at most two comparisons.

**Space** is O(h) for the calls in progress, where h is the tree's height. On a chain, h is n.
