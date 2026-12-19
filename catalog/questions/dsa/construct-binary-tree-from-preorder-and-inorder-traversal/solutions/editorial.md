## Split the lists at each root

Neither list shows the tree's shape on its own. Read together, they do.

Preorder lists a node, then its whole left side, then its whole right side. Inorder lists the whole left side, then the node, then the whole right side. So the first preorder value is always the root.

Find the root in the inorder list. Every value before it is on its left side. Say there are `k` of them. In preorder, the left side comes straight after the root, so it is the next `k` values. Everything after those is the right side.

That gives the simplest way. Scan the inorder list for the root, then copy out each side's two lists. Each side is the same question again, on smaller lists, so keep the pieces still to cut on a stack.

The pictures use a smaller tree than the first example, five values: `preorder = [5, 3, 4, 8, 7]` and `inorder = [3, 4, 5, 7, 8]`. The one below cuts one piece per step. Watch the table: the piece on top, the two copies under it. The tree grows by the first value of each copy.

<figure data-figure="cut"></figure>

It is correct, because every cut uses the two rules above, and each piece is a whole subtree. Each piece carries its own lists, so the pieces can be cut in any order.

The waste is in the scan and the copies. Each piece scans its inorder list and copies both lists. On a tree that is one long chain, as in the `left-chain` test, the pieces hold n values, then n − 1, then n − 2. That is about n²/2 work, O(n²) time. The pieces waiting at once never share a value, so they hold O(n) values.

## Position map and an explicit stack

Two changes remove both kinds of waste.

First, store each value's inorder position in a map, once, before building. A root's position is then one lookup, not a scan.

Second, stop copying. A side is a range of inorder positions, from `lo` up to, but not including, `hi`. The root at position `mid` splits it into `lo..mid` on the left and `mid + 1..hi` on the right.

Without copies, a side no longer carries its own preorder values. So which value is its root? Build the sides in the order preorder lists them: a node, its whole left side, then its whole right side. Then each side's root is simply the next unused preorder value. A stack gives that order: push the right side first and the left side last, so the left side comes off first.

The picture below runs this on the same five values. Watch `next`: it only moves right, one value for each node made. A side that is empty uses no value, and its parent gets no child there.

<figure data-figure="one-pass"></figure>

### Why the next value is always the right one

A left side is popped straight after its node is made, and preorder lists the left side straight after the node. A right side is popped only once every side above it is built. Those sides are its node's whole left side, which used exactly the values preorder lists before the right side.

Two traps break this. Pushing the left side first builds the right side first. On the `balanced` test, the right side of 4 then takes 2, a value from the left. Ending the left range one place early drops the value just before the root. On the `right-leaning` test, the left side of 5 loses 4.

A stack is used, not recursion, because the tree can be a chain of 3,000 nodes. Calls 3,000 deep can overflow the call stack in some languages.

### Cost

The map is built in one pass over inorder. There are 2n + 1 pops, one for each node and one for each empty side, and each is constant work. So the build is O(n) time. The map and the stack take O(n) space.
