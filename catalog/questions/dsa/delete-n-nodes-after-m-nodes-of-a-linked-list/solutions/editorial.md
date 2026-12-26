## Collect the kept values and rebuild

Counting off `m` nodes and then `n` nodes is easy. The hard part is that a linked list has no positions to remove at. You can only follow links forward and change them.

So start with a way that removes nothing. Walk the list in rounds. Copy the values of `m` nodes into an array, then pass `n` nodes without copying. When the list ends, build a new list from the array.

The picture below runs the first example. Watch the row of copies grow only at the start of each round.

<figure data-figure="copy-kept"></figure>

This is correct. Every node is visited once, so a list of L nodes takes O(L) time. The price is memory. The array and the new list each hold every kept value, which is O(L) extra space.

## Relink the list in one walk

The kept nodes are already in the list, in the right order. Only the links between them are wrong, so we need no copies.

To remove a whole block, change one link: the one out of the last node before the block. Point it at the first node after the block. However long the block is, that is one change.

Each round uses two markers:

1. `node` walks to the last of the `m` nodes to keep, and waits there.
2. `cut` starts just after it and passes `n` nodes.
3. `node.next = cut` removes everything between them.
4. The next round starts at `cut`.

In the picture below, watch the lower row. It loses both crossed nodes at once, when the link is written.

<figure data-figure="walk"></figure>

`node` has to wait. A singly linked list has no way back, so without `node` we could not reach the link to change.

### When the list ends early

The list can end while `node` is still keeping, or while `cut` is still passing nodes. So both inner loops check for the end as well as the count.

If `cut` runs out, it holds nothing, and the last kept node is linked to nothing. If `node` runs out first, it stops on the last node. `cut` then finds nothing after it, so nothing is removed.

The second example keeps two nodes in each round, and ends just after a keep.

<figure data-figure="keep-two"></figure>

### Why it is correct

At the start of each round, `node` is on the first node we have not handled. All links before it are already right.

The round keeps up to `m` nodes and leaves their links alone. It then links the last of them to the node after the next `n`. That node is where the next round must start, so nothing is missed or handled twice. The first node is always kept, so `head` is still the right node to return.

The count has to be exact. The version below passes only `n - 1` nodes.

<figure data-figure="one-short"></figure>

One node too few in the first round moves the start of every later round. The test `skip-one-short` catches this too. Another slip is to stop after one round, and `remove-once-only` catches that.

### Cost

Together, `node` and `cut` follow each link of the given list about once, so the time is O(L). That is no faster than copying. What we save is the memory: two markers and a counter are all we keep, so the extra space is O(1).
