## Walk to the position and relink

In a doubly linked list, every node is held from both sides. To take one out, both sides must let go of it, and at either end of the list one side isn't there.

The simplest way avoids pointers. Copy the values into an array, leave out the one at `position`, and build a new list from the rest. It works, but to remove one node from a list of 100,000, it makes 99,999 new ones. That is O(n) time and O(n) space.

Almost all of that work changes nothing. Only two pointers in the whole list lead to the node we remove:

- the left neighbour's `next`;
- the right neighbour's `prev`.

Turn both past the node, and no walk can reach it. The node itself tells us where to turn them, because its own `prev` and `next` are the two neighbours. The picture below does this on the first example. Watch the two red arrows.

<figure data-figure="links"></figure>

### Finding the node

All we get is the head, so we walk. The picture below runs the whole code: `node` walks along `next` to that position, then the two pointers change.

<figure data-figure="walk"></figure>

The walk stops on the node itself. In a singly linked list it would have to stop one node early, because a node there can't tell you what comes before it.

### The pointer people forget

The right neighbour's `prev` is easy to miss, because the list looks right without it. The picture below leaves it out. Compare the two directions.

<figure data-figure="one-way"></figure>

The test `middle-of-five` catches this. To find it yourself, always read the result back from the last node.

### The first node

The head has no left neighbour, so there is no `next` to turn. The head itself moves instead. The picture below shows what the caller reads from each node we could return.

<figure data-figure="front"></figure>

The test `first-of-three` catches a version that returns the old head.

### The last node

The last node has no right neighbour, so there is no `prev` to turn. The picture below removes it.

<figure data-figure="last"></figure>

Without that check, the code tries to set `prev` on a node that isn't there and stops with an error. The test `tail-of-two` catches it.

A list of one node meets both cases at once. The head moves to the node's `next`, which is empty, and the second step is skipped. The empty list is returned.

### Why it's correct

The walk starts at position 0 and makes `position` moves, so it stops on the right node. After the two changes, its neighbours lead to each other. Every other pair of neighbours did already. So the other nodes keep their order, and both directions agree.

### Cost

The walk makes at most `n - 1` moves for a list of `n` nodes. Turning the pointers takes the same few steps every time. That is O(n) time, the same as copying. What we save is the copy: no new nodes, so O(1) space.
