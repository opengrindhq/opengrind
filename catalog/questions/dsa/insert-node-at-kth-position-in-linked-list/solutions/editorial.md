## Copy the values and build a new list

In an array, inserting at a position is one call. A linked list has no positions to jump to. All we hold is the first node, and each node leads only to the next.

So the simplest way is to turn the list into an array. Copy every value out, insert the new value at index `k`, and build a new list from the result. The picture below does this on the first example.

<figure data-figure="copy"></figure>

It is correct, because the array keeps the order of the list. But look at the last step: to add one node, it made five. For a list of `n` nodes it stores `n + 1` values and makes `n + 1` new nodes. That is O(n) time and O(n) space.

## Walk to the node before the slot and splice

The new node goes into one gap. Every link outside that gap is already right, so the old nodes can stay where they are. Only two links matter:

- the new node's link, to the node after the gap;
- the link of the node before the gap, to the new node.

A link can only be changed from the node that holds it. So the node to find is the one just before the gap. If `k` nodes must stay in front, it is the last of those `k` nodes.

But at position 0 there is no node before the gap. The fix is an extra node in front of the head, called a dummy node. Its value is never read. Start `prev` on it and walk `k` steps. Each step passes one node of the list, so `prev` stops with exactly `k` nodes counted.

The picture below runs this on the same example. Watch the brace count the nodes, then watch the two links.

<figure data-figure="splice"></figure>

### The order of the two links

The old link after `prev` is the only way to the rest of the list. The new node must copy it before `prev` replaces it. The picture below swaps those two lines on the second example.

<figure data-figure="wrong-order"></figure>

The test `two-middle` catches this mistake too.

### Position 0

Here the dummy node earns its place. With `k = 0` the walk takes no steps, and the same two lines do the insert. The picture below shows it on the fourth example.

<figure data-figure="front"></figure>

The code returns `dummy.next`, not `head`. At position 0 the old head is no longer first. For an empty list, `dummy.next` starts as nothing and ends as the new node.

### Why it's correct

After `k` steps from the dummy node, `prev` is on the last of the first `k` nodes, or on the dummy node when `k` is 0. The new node goes right after it, so exactly `k` nodes come before it. The nodes after the gap follow in their old order, because the new node took over the link to them. At the end of the list that link is empty, so the new node becomes the last one.

Starting the walk on the head instead lands one node too far. On the test `typical-middle`, `25` would land after `40`, not after `30`.

### Cost

The walk takes `k` steps, at most `n`, and the two links take constant time. That is O(n) time in the worst case. Only the dummy node, the new node and `prev` are extra, so it is O(1) space.
