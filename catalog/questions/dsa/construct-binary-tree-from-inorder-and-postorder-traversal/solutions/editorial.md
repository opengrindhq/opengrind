## Split with a search

Neither list shows the tree's shape on its own. Read together, they do.

Inorder lists a node's whole left side, then the node, then its whole right side. Postorder lists the left side, then the right side, then the node. So the last postorder value is always the root.

Find the root in the inorder list. Every value before it is on its left side, and every value after it is on its right. Say `left_size` values come before it. Postorder lists the left side first, so its first `left_size` values are that same side. The rest, up to the root, are the right side.

Each side now has its own piece of both lists. That is the same question again, on fewer values, so a function can call itself on each side. An empty piece means there is no child there.

The picture below runs this on the fourth example. Each step takes one piece and cuts it. Watch the braces: a side holds the same values in both lists, only in a different order.

<figure data-figure="split"></figure>

It is correct because each piece holds one whole subtree, so the last postorder value of a piece is always that subtree's root.

The slow part is the search. When every node has only a left child, each root sits at the far end of its piece. The searches then look at n values, then n − 1, then n − 2: about n²/2 in all. So the time is O(n²). The calls go as deep as the tree is tall, so the space is O(n) on such a chain.

## One backward pass with a stack

We can drop the search by reading both lists from the end.

Backwards, postorder gives a node, then its right side, then its left side. So each new value is a new node, and the only question is which earlier node it hangs from.

The inorder list answers that. Read backwards, it gives a node's right side, then the node, then its left side. Let `i` mark the current place in it, starting at the end. Look at the node just added:

- **`i` is somewhere else.** That value is still on the node's right. So the node has a right side, and the next postorder value is its root.
- **`i` is on the node.** Nothing is left on its right, so that side is finished or was never there. Move `i` left and look again.

In the second case we may have to climb. If `i` now lands on a node added earlier, that node's right side is finished too, so move on past it. Stop when `i` is on a value we haven't added. That value is on the left of the last node we passed, so the new node is its left child.

The nodes we climb through are the newest ones first. A stack, a pile where the last one put on comes off first, keeps them in that order. Each new node goes on top. A node comes off when `i` reaches it.

The picture below runs this on the same example. Watch the crossed values: each one is a node whose right side is finished.

<figure data-figure="backward"></figure>

### Why the left side can't come first

The common slip is to read postorder from the end but build the left side first. On `balanced-seven`, the root is 50 and the next value from the end is 80. That value is on the right of 50, but the slip hangs it on the left. Whenever a node has both sides, the values from the end are its right side's.

Another slip is to move `i` on every pass. It moves only when a node comes off the stack.

### Cost

Each node goes on the stack once and comes off at most once. So all the pops together are at most n, and the time is O(n). The stack can hold every node when the tree is one chain to the right, so the space is O(n). There are no nested calls, so a chain of 3,000 nodes can't overflow the call stack.
