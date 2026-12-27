## Settle the leaves, then work upward

You can't judge a node by looking at the node alone. It stays if any path through it reaches the limit, and those paths end further down.

The simplest way takes each node in turn and searches every leaf below it. If one of those paths reaches `limit`, the node stays. This is correct, but the searches overlap. In a single line of 5,000 nodes, they look at about 12.5 million nodes in all. The time is O(n × h), where h is the height of the tree.

Most of that work repeats. Every path through a node also runs through one of its children, unless the node is a leaf. So a node with children stays exactly when at least one child stays. A leaf has only one path, and that path's total settles it.

So we need two things: the total at every leaf, and an order that puts children before their parent.

### Totals first, from the top

A node's total is its parent's total plus its own value, so totals are worked out from the root down. We keep a stack, a pile where the last node put on is the first taken off. Take a node off, write it in a list with its total, and put its children on the stack.

The picture below does this for the fourth example. Watch each child's total come from its parent's.

<figure data-figure="list-totals"></figure>

A node's children join the stack only when the node itself is written down. So every parent comes before its children in the list.

### Then judge, from the bottom

Now read the list from its end. A leaf stays if its total is at least `limit`. For any other node, cut the link to each child that is gone. The node stays if it still has a child.

In the picture below, compare the `7` with the `-3`. The `7` has a high total and goes. The `-3` has a low one and stays.

<figure data-figure="settle"></figure>

Judging children before their parent is called a post-order, or bottom-up, walk. A recursive function can do the same in fewer lines. But this tree can be 5,000 levels deep, and Python stops at about 1,000 nested calls by default.

### Why it is correct

A leaf is on one path, so its total decides it. When the walk reaches any other node, its children are judged for good. If one stayed, a path through it reaches the limit, and that path runs through this node too. If none stayed, no such path exists. So each judgement is right, all the way up to the root.

If the root goes, the answer is an empty tree.

### Three near-misses

The first removes a node when its own total is below the limit. Values further down can still lift the path. The picture below runs this on `[-5, 10, -10, 20, 30, null, -40]` with limit `5`.

<figure data-figure="own-total"></figure>

The second cuts the links first and only then asks whether the node is a leaf. In the fourth example, the `7` has lost its child by then. It looks like a leaf with total 12, and wrongly stays. Only the leaves of the tree as given end a path.

The third keeps a leaf only when its total is above the limit. On `[7]` with limit `7`, the node must stay.

### Cost

Each node is listed once and judged once, so the time is O(n). The list, the stack and the record of which nodes stay hold at most n nodes each, so the space is O(n).
