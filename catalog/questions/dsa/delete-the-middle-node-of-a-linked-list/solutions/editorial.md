## Count the nodes, then walk to the middle

The middle depends on how long the list is, and nobody tells us that. A linked list only lets us follow links forward, one node at a time.

So count first. Walk the whole list once to find `size`. The middle is at position `size / 2`, rounded down.

Now walk again from the head. To take a node out, you change the link that leads into it. That link belongs to the node before. So stop at position `middle - 1`, one short of the middle, and link that node past the next one.

The picture below walks the first example. Watch where `prev` stops on the second walk.

<figure data-figure="count"></figure>

This takes O(n) time and O(1) space. The price is a second walk from the front. An interviewer will often ask you to do it in one.

## Fast and slow pointers

We only counted the nodes to know when we were halfway. A second pointer can tell us that without any count.

Start `slow` and `fast` on the head. In each pass, `slow` follows one link and `fast` follows two. So `slow` has always gone half as far as `fast`. When `fast` runs out of list, `slow` is on the middle node.

We also need the node before the middle, because its link is the one to change. So before `slow` moves, `prev` takes the node it is about to leave.

In the picture below, watch the two rows under the list. The row for `fast` is twice as long as the row for `slow` at every step.

<figure data-figure="walk"></figure>

This is called fast and slow pointers.

### Where fast stops

`fast` moves two links at a time, so it can run out in two ways. With an odd count it stops on the last node. With an even count it steps off the end, just past the last node. The loop has to check for both: `fast` itself, then `fast.next`.

The picture below runs the fourth example, which has six nodes.

<figure data-figure="walk-even"></figure>

### Why it is correct

After `k` passes, `slow` is at position `k` and `fast` has followed `2k` links.

- **Odd count.** `fast` is on the last node, position `n - 1`, so `k` is `(n - 1) / 2`. That is `n / 2` rounded down.
- **Even count.** `fast` has followed all `n` links, counting the last node's link to the end. So `k` is exactly `n / 2`.

Both are the position the question asks for. Stopping a pass early breaks the even case. If the loop ends as soon as `fast` has fewer than two nodes after it, `[5, 6, 7, 8]` loses the 6 instead of the 7.

### When there is one node

With one node, `fast` has no next node, so the loop never runs. `slow` is still on the head and `prev` is still empty. There is no link to change, so return `head.next`, which is the empty list. Code that skips this check fails on `[9]`.

With two nodes or more, the loop runs at least once. Then `prev` holds a node, and the head stays.

### Cost

`fast` goes through the list once and `slow` covers half of it, so the time is O(n). Three pointers are all we keep, so the space is O(1).
