## Count the nodes, then walk to the middle

The middle depends on how many nodes there are, and nobody tells us that. A linked list only lets us follow links forward, one at a time.

So count first. Walk the whole list once and call the number of nodes `count`. Number the positions from 0, so a node's position is also how many links it is from the head. The middle is then at position `count / 2`, rounded down.

Now go back to the head and follow that many links. The picture below runs the first example. Watch `node` walk the list twice.

<figure data-figure="count"></figure>

Rounding down is right for both kinds of list. Five nodes give position 2, the only middle. Six nodes give position 3, the second of the two middle nodes. Rounding up goes one node too far on an odd count: `[10, 20, 30, 40, 50]` returns the list from 40 instead of from 30.

This takes O(n) time and O(1) space. The price is a second walk from the front. An interviewer will often ask you to do it without counting.

## Fast and slow pointers

We only counted to know when we were halfway. A second pointer can tell us that.

Start `slow` and `fast` on the head. In each pass, `slow` follows one link and `fast` follows two. So `slow` has always gone half as far as `fast`. When `fast` runs out of list, `slow` is on the middle node.

In the picture below, watch the two rows under the list. The row for `fast` is twice as long as the row for `slow` at every step.

<figure data-figure="walk"></figure>

This is called fast and slow pointers. Nothing has to be copied or cut. Returning `slow` returns the middle node with every node after it still linked.

### Where fast stops

With an odd count, `fast` lands on the last node. With an even count, it steps off the end, just past the last node. The picture below runs the fourth example, which has six nodes.

<figure data-figure="walk-even"></figure>

So the loop has to check both `fast` and `fast.next`. Checking only `fast.next` crashes on an even count, such as `[9, 2, 7, 7]`. There, `fast` is already past the end when the code asks for its next node. Checking only `fast` crashes on a list of one node.

### Why it is correct

After `k` passes, `slow` is at position `k` and `fast` has followed `2k` links.

- **Odd count.** `fast` is on the last node, position `n - 1`, so `k` is `(n - 1) / 2`. That is the one middle node.
- **Even count.** `fast` has followed all `n` links, counting the last node's link to the end. So `k` is `n / 2`, the second middle node.

Stopping a pass early breaks the even case. If the loop also ends when `fast` has only one node after it, `[3, 1, 4, 1, 5, 9]` returns the list from 4, the first middle node. The answer starts at the 1 after it.

### Cost

`fast` goes through the list once and `slow` covers half of it, so the time is O(n). Two pointers are all we keep, so the space is O(1). That is about as many links followed as counting first. What we save is the second trip from the front.
