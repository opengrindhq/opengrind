## Move the last node to the front, k times

One shift is easy to describe but slow to do. The node we need is the last one, and the only way to reach it is to walk there from the head.

The simplest way is to do what the question says. Walk to the last node, cut it off, and link it in front of the head. Repeat `k` times.

The picture below runs this on the first example, where `k = 7`. The nodes are set out in a ring, and the list runs clockwise from `head`. The red cross is the gap: the last node links to nothing. Watch what a shift changes.

<figure data-figure="every-shift"></figure>

No node ever changes its place in the ring. Each shift only moves the gap, and the head with it, back by one node.

The answer is right, but every shift walks the whole list. That is O(k × n) time and O(1) space. With 500 nodes and a `k` of two billion, it can't finish.

## Count the nodes, close the ring, and cut it at the new tail

The picture above holds two shortcuts.

First, after five shifts the gap was back where it began. A list of `n` nodes returns to its start after every `n` shifts, a full lap. So only the remainder, `shift = k % n`, matters. To find `n`, walk the list once and count. The same walk finds the last node, `tail`.

<figure data-figure="measure"></figure>

Second, the shifts that are left only move the gap. So move it once, straight to its final place. The last `shift` nodes go to the front, so the new gap belongs just before them. The node before the gap is the new tail, `n - shift - 1` links after the head.

The picture below does this for the same example. Watch the two links that change.

<figure data-figure="move-the-gap"></figure>

### Why it's correct

The new list starts with the last `shift` nodes, in their old order. The other nodes follow, also in their old order. That is what `shift` single moves would give, and the full laps we dropped change nothing.

### Two traps

**A remainder of zero.** When `k` is a multiple of `n`, no node moves, so return `head` at once. The picture below shows the version without that check, on the test `whole-laps-trap`.

<figure data-figure="no-gap"></figure>

**Taking `n` away only once.** On the test `big-shift-trap`, the list has 3 nodes and `k = 7`. One subtraction leaves 4, which is still more than a lap. Use `%`, which drops every full lap.

An empty list has no nodes, and `k % 0` has no answer. So check for an empty list before dividing. A list of one node can return at once too, since no shift changes it.

### Cost

Counting visits each node once, and the walk to the new tail visits fewer than `n`. That is O(n) time, whatever `k` is. A few pointers and numbers are stored, so it is O(1) space.
