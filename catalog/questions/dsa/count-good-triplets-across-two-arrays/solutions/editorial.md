## Scan both sides of every middle value

A triplet must keep its order in two arrays at once. Trying every set of three values is hopeless for 100,000 values: there are about 167 trillion sets.

But every good triplet has exactly one middle value. So fix the middle and count what can go on each side of it. Call the number of values before it in both arrays `left`. Call the number after it in both arrays `right`.

Take any value from the left group, then the middle, then any value from the right group. The first comes before the middle and the last comes after it, in both arrays. So the three are always a good triplet, and the middle has `left × right` of them.

The picture below runs this on the second example, one middle at a time. Watch the values with no colour. They are on one side of the middle in `nums1` and on the other side in `nums2`, so they can't be used.

<figure data-figure="each-middle"></figure>

It is correct, because each good triplet is counted once, at its own middle value. The slow part is the scan: every middle looks at all `n` values. That is O(n²) time, about 10 billion looks for 100,000 values. The positions and the two groups take O(n) space.

## Fenwick tree over positions in the second array

Two counts per middle is twice the work. But one of them comes free.

Walk `nums1` from left to right and mark each value as passed once you leave it. At any middle, the passed values come earlier in `nums1`, and the others come later. So one look at `nums2` gives both counts:

- **Left** is how many passed values sit before the middle.
- **Right** is how many values not yet passed sit after the middle.

Say the middle is at place `p` in `nums2`, and `i` values are passed. There are `n - 1 - p` places after it. Of the passed values, `left` are before it, so the other `i - left` are after it. Everything else after it is not yet passed: `right = (n - 1 - p) - (i - left)`.

The picture below walks the second example. Count grey on one side of the middle and white on the other.

<figure data-figure="one-walk"></figure>

### Count the passed values quickly

Only `left` is left to find: how many passed places are below `p`? Checking them one by one is slow again. So we keep counts for blocks of neighbouring places.

Write a block's number as a sum of powers of two. The smallest of them is how many places it counts, and the code gets it with `j & -j`. The picture below shows the blocks, one read and one update.

<figure data-figure="blocks"></figure>

- **To read the count before place `p`,** start at block `p`. Step down by the block's size until you reach 0.
- **To mark place `p`,** start at block `p + 1`, which ends at that place. Step up by the block's size until you pass the last block.

This set of blocks is called a Fenwick tree, or binary indexed tree. Here is the same walk with the left counts read from it.

<figure data-figure="count-with-blocks"></figure>

### Why it's correct

When the walk reaches a middle value, the blocks hold exactly the values before it in `nums1`. The read keeps those that are also before it in `nums2`, which is `left`. The subtraction removes the passed values from the places after it, which leaves `right`.

Skipping that subtraction is the tempting mistake. It counts values that come after the middle in `nums2` but before it in `nums1`. With `nums1 = [3, 1, 0, 4, 2, 5]` and `nums2 = [0, 2, 1, 5, 4, 3]` it returns 12, but the answer is 1.

### Cost

Each value does one read and one update. Each step of a read or an update moves to another power of two, so there are at most about 17 steps for 100,000 values. That is O(n log n) time. The positions and the blocks take O(n) space.

Two arrays in the same order give about 167 trillion triplets, so the total needs a 64-bit integer.
