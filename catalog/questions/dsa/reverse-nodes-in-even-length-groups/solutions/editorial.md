## Count each group, then turn the even ones

The groups grow by one each time, so it is easy to say how big each one should be. The last group is the catch: the list may end before it is full. And each reversed group must be joined to the list on both sides.

### Start with an array

Copy the values into an array. Cut it into pieces of 1, 2, 3 and so on, reverse each piece of even length, and build a new list.

This is correct, and it takes O(n) time for `n` nodes. It also takes O(n) extra space, for the array and the new nodes. But the nodes we need are already in the list. Only some of their links must change.

### Count before you change anything

A group's size only says how many nodes it has room for. So walk ahead and count the nodes that are really there, stopping at `size` nodes or at the end of the list. That count decides: even means reverse, odd means leave alone.

We also keep `prev`, the node just before the group, so a reversed group can be joined back on. The first group has no node before it. So we put a placeholder, a dummy node, in front of the head.

The picture below runs `[1, 2, 3, 4, 5, 6, 7, 8]`, one group a step. Watch the last row of the table, where the two numbers differ.

<figure data-figure="groups"></figure>

### Turn one group

The group's first node will end up last. So it must lead to `after`, the node just past the group. That is why `new_head` starts on `after`, and not on nothing.

Then take the nodes one at a time. Save the next node, link this one to `new_head`, and move `new_head` onto it. At the end, link `prev` to `new_head`. The picture below shows every link. Watch the lower row: it loses a node while a group is being turned, and gets it back when the group is joined.

<figure data-figure="links"></figure>

`prev` then moves to the last node of the group. After a reversal that is `first`, not `last`, because the two have changed places. If `prev` moves to `last` instead, the next group starts in the wrong place, and `example-1` fails.

### Why it is correct

At the start of each round, everything up to `prev` is finished, and everything after it is untouched. A round counts the next group, changes only the links in and around it, and moves `prev` to its end. So both facts hold again for the next round. When nothing follows `prev`, every group is done.

### The near miss

It is tempting to reverse a group only when it is even and full. The picture below shows what that does to a short last group. The test `partial-even-tail` catches it too.

<figure data-figure="full-only"></figure>

The opposite slip is to test `size` instead of `count`. In `odd-short-tail`, the last group has room for 4 but holds 3, so it must stay as it is.

### Cost

Each node is counted once and turned at most once, so the time is O(n). The array was just as fast. What we save is memory: a few markers and two counters are all we keep, so the extra space is O(1).
