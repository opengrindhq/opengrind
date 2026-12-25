## Find the root, then walk the whole tree in order

You are standing on one node in the middle of a tree. The next larger value may be below you or above you, and nobody hands you the root.

We can still reach the root: follow parent links until there are none. From there, visit the tree in order. That means a node's left side first, then the node, then its right side. In a search tree this visits the values from smallest to largest. So the node visited right after the given one is the answer.

The picture below asks what comes after 48. Watch how many nodes turn blue before the answer appears.

<figure data-figure="whole-walk"></figure>

If the given node is visited last, nothing comes after it, and the answer is `-1`.

This is correct, but it may visit every node to find one: O(n) time. The walk keeps the nodes it still has to come back to on a stack. That is O(h) space, where `h` is the height of the tree. Use a loop, not recursion: a chain of 100,000 nodes can run out of call stack in many languages.

## Go down on the right, or climb to the first bigger value

The walk ignores what we already know: the given node's own place in the tree. The next larger value can only be in one of two places, and the node's right child tells us which.

**The node has a right side.** Everything on that side is bigger than the node. Any bigger value outside it is bigger than that whole side too. So the answer is the smallest value on the right side: go right once, then left until there is no left child.

The picture below starts at 20. Watch each move left rule out the node it came from.

<figure data-figure="smallest-on-the-right"></figure>

**The node has no right side.** Then the answer is above, if there is one. Climb the parent links and stop at the first value bigger than the node's. From 48, the climb meets 45, 40 and 20, all smaller. Then it meets 50, and that is the answer. If the climb passes the root, no value is bigger and the answer is `-1`.

The full walk visited eight nodes to answer this. The climb looked at four.

### Why the first bigger one is right

Say the climb stops at a node called B. The given node is on B's left side, and it is the largest value there. So nothing on that side fits between the two. Everything else that is bigger than B's left side is bigger than B as well.

### Cost

Both cases follow one path, down or up, so the time is O(h). Only the current node is stored, so the space is O(1). In a chain, `h` can be as large as `n`.

## Climb by side, without comparing values

The climb doesn't need the values at all. The side we come up from says the same thing.

If we come up from a right child, the parent is smaller than everything we have climbed through. If we come up from a left child, the parent is bigger. So climb while we come from the right, and stop at the first parent we reach from its left child.

The picture below climbs from 48. The blue part is a subtree, and the given node is always the largest value in it. Watch it grow until a line says "left".

<figure data-figure="climb-by-side"></figure>

If every step up comes from the right, the climb passes the root. The blue part is then the whole tree, so nothing is bigger. The third example does this, starting from 9.

<figure data-figure="past-the-root"></figure>

### The traps

Returning the parent without checking the side fails on 48 above: its parent holds 45, which is smaller. The climb has to go on.

Returning the right child itself fails on 20 above. Its right child holds 40, but 30 and 25 are smaller and still bigger than 20.

### Cost

It is the same path as before: O(h) time and O(1) space. This version also works when values can't be compared, because it reads only the links.
