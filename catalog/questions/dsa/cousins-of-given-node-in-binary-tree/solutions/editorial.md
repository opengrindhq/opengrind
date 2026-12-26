## Leave out the children of the target's parent

A cousin can sit in a far branch of the tree. A node links only to its own children, so there is no way to step across from the target to its cousins.

### Brute force

Take each node in turn and search down from the root to find its depth and its parent. Do the same for the target, then compare. This is correct, but every search can pass through the whole tree. With 100,000 nodes that is up to 10 billion steps, or `O(n^2)`. Nearly all of it goes over the same links again.

### Collect one level at a time

Call all the nodes at one depth a level. **The children of one level are exactly the next level**, so one trip down the tree finds each level from the one above it. As we collect a child, we know which node it came from. We note that node as its parent.

The picture below runs this on the first example. Watch the list: each node arrives with its parent beside it.

<figure data-figure="find-level"></figure>

This is a breadth-first search: it finishes each depth before it goes deeper. It never misses a node, because every node below the root is a child of some node one level up.

### Check the parents

The level in hand now holds three kinds of node: the target, its sibling if it has one, and its cousins. The first two have the target's parent, and no other node does. So **keep every node whose parent is not the target's parent**. That one check leaves exactly the cousins.

<figure data-figure="check-parents"></figure>

Compare parents only after the target is found. Until then we don't know which parent to leave out.

The kept values are in left-to-right order, which may not be increasing order. In the tree `[50, 90, 30, 20, 10, 70, 40]` with target 70, we keep 20 and then 10. So sort before returning.

If the target is the root, it is alone on its level and the answer is empty. The root has no parent, and the check still works: it compares "no parent" with "no parent" and leaves the root out.

### Two near-misses

The first keeps the whole level except the target. It forgets that a sibling is at the same depth too.

<figure data-figure="depth-only"></figure>

The second starts keeping nodes only after it meets the target. That loses every cousin on the left.

<figure data-figure="right-side-only"></figure>

### Cost

Each node is collected once, which is `O(n)`. Sorting the `k` cousins adds `O(k log k)`. A level can hold about half the tree, so the total is `O(n log n)` time in the worst case.

The lists hold at most two levels at once, so the space is `O(n)`.

A tree can also be one long chain of 100,000 nodes. A function that calls itself once per level can run out of stack where the call depth limit is small. This walk uses a loop, so depth is no problem.
