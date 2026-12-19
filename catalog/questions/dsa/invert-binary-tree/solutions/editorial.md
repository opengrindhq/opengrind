## Build a mirrored copy

Every node's children must trade places. The catch is that one swap high in the tree moves whole sides at once.

The picture below starts from the first example. It swaps only the top node's two children, then sets the result beside the tree we want. Crossed-out nodes are on the wrong side.

<figure data-figure="top-only"></figure>

The top swap moves each side as one block, so nothing inside a side changes order. In the mirror, node 10 is left of node 7. After the top swap alone, node 7 is still on the left.

So a mirrored tree keeps its top node. On its left goes the mirror of the old right side, and on its right the mirror of the old left side. Each side is a smaller tree, mirrored the same way. An empty side stays empty, and that is where it stops.

That gives a first answer. Build a new tree: for each node, make a new node with the same value. Its left child is the mirrored copy of the old right side, and its right child is the mirrored copy of the old left side. The original tree is never touched.

**Time** is O(n) for n nodes, because each node is copied once. **Space** is O(n) for the new nodes, plus one open call for each level of the branch being copied.

## Swap children on the way back up

The copy needs no new nodes if we reuse the old ones. The trick is the order: mirror both sides of a node first, then swap them.

Each call inverts its node's left side, then its right side, and only then swaps its own two children. A missing child is an empty tree, so its call returns nothing at once. A node is handled after everything below it. This order is called a post-order walk. It is a kind of depth-first search, which goes down one branch as far as it can before trying the next.

The picture below runs it on the same tree. Each circle is a place in the tree, and its number is the node sitting there at that step. Green marks the call at work, and blue the nodes that are done. Watch node 2: both its children are blue before it swaps, and each moves as a whole block.

<figure data-figure="swap-up"></figure>

It is correct because of what a node sees when it swaps. Each side below it is already a mirror. A swap moves each side whole, so each stays a mirror, and the two end up on the right sides. A node with no children is its own mirror. So every call returns its part of the tree mirrored, and the top call returns the whole tree.

Swapping first and then mirroring each side also works. What matters is that every node swaps exactly once.

A node with one child must still swap, so that child moves to the other side. Swapping only at nodes with two children fails the test `left-only`. It is the tree 6 with only a left child 2, and the 2 must end up on the right.

One order does matter: the writes. Writing `root.left = invert(root.right)` and then `root.right = invert(root.left)` reads the left child after it was replaced, so both sides end up the same subtree. Keep both results in names first, as the code does. And check for an empty tree before reading a node's children, or the code crashes on the test `empty-tree`.

**Time** is O(n). There is one call per node and one per missing child, and a tree of n nodes has n + 1 missing children. **Space** is O(h), where h is the tree's height, because one call stays open for each level of the current branch. That is about log n for a balanced tree and n for a chain. No new nodes are made.

A tree here has at most 100 nodes, so the depth of calls is never a problem. For a very deep tree, a stack of nodes still to visit does the same job without recursion.
