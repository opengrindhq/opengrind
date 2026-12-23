## Count each value by rescanning

A repeated value must vanish completely, its first copy included. But standing on the first copy, we can't know from that node alone that another one follows.

The plain way is to count. Copy all the values into an array. For each node, read the whole array and count its value. If the count is more than one, unlink the node.

In the picture below, the brace spans everything read at that step.

<figure data-figure="count-again"></figure>

It counts in the copy, not in the list, so removing a node can't spoil a later count. But every node costs a full read of the array: O(n²) time and O(n) space. The two 4s even pay for the same count twice.

## Count every value once, then filter

Count each value once and remember the result. The first walk fills a table with how many nodes hold each value. The second walk looks up each node's value, and unlinks the node if its count is above one.

<figure data-figure="look-up"></figure>

Each node is visited twice, so this takes O(n) time. The table holds one entry for each different value, so it takes O(n) space. It would work on a list in any order. Ours is sorted, and we haven't used that yet.

## Skip whole runs in one pass

In a sorted list, all copies of a value stand side by side, in a run. So one comparison with the next node tells us whether a value repeats. No count is needed.

Use two pointers. `node` is on the first node of the value being checked. `prev` is on the last node we know we keep.

- **The next node has the same value:** the whole run must go. Move `node` past every copy, then link `prev` to where `node` stopped.
- **It has a different value, or there is no next node:** this value appears once. Move `prev` onto it, and `node` one further.

The first node may have to go too, and then nothing stands before it to link from. So we put an extra node in front, called a dummy node, and start `prev` there.

Watch `prev` in the picture below. It moves only onto green nodes.

<figure data-figure="walk"></figure>

At the end, return `dummy.next`, not `head`. Here `head` is still the first 4, which is out of the list.

### After a run, prev stays

When `prev` links past a run, it is tempting to move it onto the node after the run. But that node may start a run of its own. The picture below has two runs in a row.

<figure data-figure="back-to-back"></figure>

The first run also shows why `node` moves in a loop. Skipping just two nodes would leave the third 2 behind.

### Why it is correct

Everything up to `prev` is final: it holds exactly the values seen so far that appear once. A run never adds to it. A single value joins it when `prev` moves onto its node. When `node` reaches the end, that covers the whole list.

### The trap: no dummy node

Without the dummy, `prev` has to start on `head`, a node nobody has checked. On `2, 2, 3` the first 2 can't be removed.

<figure data-figure="no-dummy"></figure>

It returns `2, 3`, but the answer is `3`.

### Cost

`node` only moves forward, one link at a time, so the pass takes O(n) time. We change links in the list we were given and keep a few pointers, so the extra space is O(1).
