## Collect the nodes in the new order, then re-link them

A child list has to go between a node and its next node. But a node has only one `next` pointer. Point it at the child, and the way to the old next node is gone.

One way round this is to change no link until we know where every node goes. First walk the whole structure and write the nodes down in their new order. That order is a node, then everything in its child list, then the node after it.

A stack keeps the nodes we still have to visit. When we take a node off, we put its next node on first and its child on top. The top comes off first, so the child list is finished before the next node. Going down before going on like this is called a depth-first traversal.

The picture below runs this on the fourth example. Watch the orange nodes: they wait while a child list is visited.

<figure data-figure="collect"></figure>

Now go through the order once more. Each node's `prev` is the node before it, its `next` is the node after it, and its `child` is `null`. Overwriting links is safe here, because the order already holds every node.

Each node goes on the stack once and is linked once, so this is O(n) time. The order holds every node at the same time, so it is O(n) space. Most of it isn't needed: only the links next to a child list ever change.

## Flatten each child list, then splice it in

A child list is a list of the same kind, so the same walk can flatten it first. After that, only the links at its two ends have to change. Linking a list into a gap like this is called splicing.

So walk along the list. When a node has a child, do four things:

1. Save its next node as `rest`.
2. Flatten the child list with a call of the same function. The call returns the last node, `tail`.
3. Link the node with the first child node, and `tail` with `rest`, both ways.
4. Clear the `child` pointer and walk on from `rest`.

The picture below runs this on the same example. The calls go down to the deepest list before any link changes. Then watch the orange nodes: those are the only ones whose links change.

<figure data-figure="splice"></figure>

If there is nothing after the node, `rest` is `null` and there is no second pair to link. Then `tail` becomes the last node of this list too. The third example ends that way.

### Why nothing is lost

Every link we overwrite was saved first. The old next node is in `rest`, and the child is read before `child` is cleared. When a call returns, its list is flat and we hold both its ends. So one splice puts all of it in the right place.

Without `rest`, the rest of the level disappears. The picture below shows it on the test `trap-middle-child`.

<figure data-figure="lost-rest"></figure>

The other near-miss is to set the `next` pointers and forget the `prev` ones. Reading forward, the list looks right. On `trap-prev-links`, node 3 then still points back at 1, when it should point at 2.

### Cost

The walk visits each node once, and each splice changes a fixed number of links, so this is O(n) time. The extra space is one waiting call for each level of nesting. That is O(d) for a depth of `d`, and in the worst case, where every node hangs below the one before, `d` is `n`.
