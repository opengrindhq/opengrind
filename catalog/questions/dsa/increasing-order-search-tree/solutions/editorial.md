## Collect the nodes in order, then chain them

The chain is built from the same links that lead us through the tree. Change a link too early, and we lose the nodes behind it.

The simplest cure is to finish reading before changing anything. Everything smaller than a node is in its left subtree, and everything larger is in its right subtree. So list the left side first, then the node, then the right side. This is an **in-order traversal**, and in a search tree it gives the values from smallest to largest.

A stack, where the last node put on is the first taken off, remembers the nodes whose left side is not finished. Go left as far as possible, putting each node on the stack. Take the top node off, add it to the list, and do the same on its right side.

The picture below walks the first example. Watch what waits on the stack, and how the list rises.

<figure data-figure="list-in-order"></figure>

Now links can change safely, because the list holds every node. Go down it. Clear each node's left link, and point the previous node's right link at it. A spare node called `dummy` stands in front, so the first node has a previous node too.

Every node is listed once and linked once, so this takes O(n) time. The list holds all n nodes, which is O(n) extra space.

## Relink during one in-order walk

The list only tells us which node comes next. But the walk already takes the nodes in that order. So we can link each node the moment it comes off the stack.

Keep `tail`, the last node of the chain. For each node taken, clear its left link, point `tail.right` at it, and make it the new `tail`. The picture below runs this on the first example. Watch the right link of node 2: it moves from 4 to 3.

<figure data-figure="link-as-you-go"></figure>

### Why no node is lost

Two links change at each step, and we need neither of them again.

- **The node's left link.** Its whole left subtree is already in the chain.
- **The right link of `tail`.** The walk went right from `tail` as soon as it took it. So `tail`'s right child has already been reached: it is the node being taken, or it is waiting on the stack.

The last node needs no clean-up. It holds the largest value, so it never had a right child.

The trap is linking a node when we first meet it, before its left side. On `[6, 2, 9]` that puts 6 at the front, but 2 must come first.

### Cost

Each node goes on the stack once and comes off once, so this is O(n) time.

The stack only holds nodes on one path down from the root. That is O(h) space, where h is the height of the tree. A balanced tree of 100 nodes needs at most 7 places. A tree that is one long line to the left needs all 100.
