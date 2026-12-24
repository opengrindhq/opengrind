## Add up the range on every query

If the list never changed, we could work out some sums once and reuse them. Here it changes between the questions, so any sum we keep can go out of date.

The simplest answer is to keep nothing but the list. An update writes one number. A sum loops from `left` to `right`, adding as it goes.

The picture below runs the third example, one call per step. Watch how many boxes each call colours.

<figure data-figure="each-range"></figure>

It is correct, because every sum reads the list as it is now. An update is O(1), but a sum can take O(n). At the limits, 30,000 sums over 30,000 numbers are about 900 million additions. It needs O(n) space for the list.

## Keep running totals and rebuild them after each update

Now make sums cheap. Store the running total up to each number. A range is then the total at `right` minus the total just before `left`. When `left` is 0, nothing comes before it, so subtract 0. These totals are called prefix sums.

The picture below runs the same calls. Watch how far the orange runs at each update.

<figure data-figure="fix-totals"></figure>

A sum is O(1). But a number is counted in every total from its own index to the end, so an update costs O(n). The list and its totals take O(n) space.

We have moved the slow part, not removed it. One approach has slow sums, the other slow updates, and the calls can be mostly either.

## Use a binary indexed tree

The running totals fail because one number sits in too many of them. So store sums of shorter blocks, where each number is in only a few, and a few blocks still make any running total.

Count positions from 1, so index `i` is position `i + 1`. Block `k` holds the sum of the numbers ending at position `k`. How many is the smallest power of two in `k`: since 6 = 4 + 2, block 6 adds two numbers. In code that is `k & -k`, the lowest set bit.

The picture below shows the blocks, then what a read and a change touch.

<figure data-figure="blocks"></figure>

- **To read** the first `k` numbers, add block `k`, then step down by its length. Repeat until 0.
- **To change** the number at position `k`, fix block `k`, then step up by its length. Repeat until past the end.

A range still needs two reads: everything up to `right`, minus everything before `left`. An update adds the change, `val` minus the old number, to each block it reaches.

The picture below answers the same calls this way. Compare the few orange sums with the long orange run before.

<figure data-figure="with-blocks"></figure>

This is a binary indexed tree, also called a Fenwick tree.

### Why it's correct

Reading steps down by exactly the numbers just added. So the next block ends where the last one began, and nothing is missed or counted twice.

Changing steps up from block to block. After block `k`, the next block that holds the position is `k` plus its length, and the blocks between them start later. So every block holding the number is fixed, and no other.

The usual slip is adding the new number, not the change. The picture below runs that mistake on `[10, -10, 10]`.

<figure data-figure="add-new-number"></figure>

The old number stays counted, so every later sum over it can be wrong. Updating a number to the value it already has should change nothing, but with this mistake it changes the sums.

### Cost

Each step down removes one power of two from `k`, and each step up moves to a block at least twice as long. So a read or a change touches at most about log₂ n blocks: 15 for 30,000 numbers. Both calls take O(log n) time.

Making the object adds the numbers in one by one, which is O(n log n). The blocks and the list take O(n) space.
