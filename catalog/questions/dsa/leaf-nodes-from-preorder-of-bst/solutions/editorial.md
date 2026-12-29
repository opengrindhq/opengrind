## Fill each node's two child places

The tree is there, but flattened into a list. A leaf is easy to see in a drawing. In the list, we must work out which entries sit below which node.

The simplest way is to put the entries back in their places. Every node has two child places, left and right. The next entry always belongs to the newest node that still has a free place, because a left subtree is written in full before the right one starts.

So keep a pile of nodes that still wait for a child, newest last. When an entry fills a node's right place, that node is done and leaves the pile. If both its places got `-1`, it is a leaf.

The picture below runs this on the fourth example. Watch which node each entry goes under, and what the pile holds.

<figure data-figure="fill-places"></figure>

The pile is a stack: the newest node is always served first. Recursion would do the same job, but a tree can be a chain of 100,000 nodes, and that many nested calls can overflow the call stack.

Each entry joins and leaves the pile at most once, so this is O(n) time. The pile holds at most one node per level, so the extra space is O(h) for a tree of height `h`. On a chain going left, that is every node.

## Scan for the leaf pattern

Look again at when each leaf was found. The entry that finished node 15 came two entries after it, and so did the one that finished node 30. Nothing ever came between a leaf and its two missing children.

That is no accident. The listing writes a node, then its left side, then its right side. An empty side takes exactly one entry, `-1`. **So a node is a leaf exactly when the two entries after it are both `-1`.** We don't need the tree or the pile, only three neighbours at a time.

The picture below scans the same listing. Watch node 10. Its first `-1` looks like a leaf, but the entry after that is 15, its right child.

<figure data-figure="three-entries"></figure>

### Why it is correct

Take any node and read the entry after it. If it is a value, that is the left child, so the node is not a leaf. If it is `-1`, the left side is over, and the next entry starts the right side. A value there is the right child, and `-1` means there is none. All three cases are settled by two entries.

The leaves also come out in the right order. The listing finishes everything on a node's left before it starts on the right. So of any two leaves, the one further left is read first.

The near miss is to check only one entry after the value. On `[5, -1, 7, -1, -1]` that returns both 5 and 7. But 7 is the right child of 5, so the answer is 7 alone.

Stop two entries before the end. The last two entries can't be leaves, since a leaf needs two more after it.

### Cost

One pass looks at three entries per step, so this is O(n) time. Apart from the answer, it stores only a position and three values, which is O(1) extra space. The search tree's order was never used: the same scan works on any binary tree written this way.
