## Compare every pair

The inequality uses four numbers from two positions. The simplest way is to put every pair into it and count the ones that hold.

The picture below does this on the last example, one pair at a time. Each green cell is a pair that counts.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 positions make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

Notice that each position always brings the same single number, `nums1 - nums2`. Call it the position's **gap**. Every pair is only a comparison of two gaps.

## Keep the earlier gaps in sorted order

Write the inequality with gaps, and move the later one to the other side:

`gap[i] <= gap[j] + diff`

Now the right side depends on `j` alone. So each position `j` sets one limit, its own gap plus `diff`. Its pairs are the earlier gaps at or below that limit.

In the picture below, each step fills in one position's gap and limit. The earlier gaps that count turn green.

<figure data-figure="one-limit"></figure>

Walk left to right, and the gaps already passed are exactly the earlier ones. If we keep them sorted, the ones that count are all at the front. A binary search finds where they end, and that place is the count. Then the new gap goes into the list for later positions to use.

<figure data-figure="keep-in-order"></figure>

The search must stop after the gaps equal to the limit, since "at most" includes them. On the test `exact-bound-trap`, stopping before them returns 0, but the answer is 1.

The search takes O(log n) steps. The insert is the slow part: it moves every gap after that place. When the gaps keep falling, each one goes in at the front and moves all the others. So the worst case is O(n²) time, with O(n) space.

## Count earlier gaps with a Fenwick tree

The sorted list does more than we need. We never ask for the gaps themselves, only how many are at or below a limit. And a gap lies between −20,000 and 20,000, so there are just 40,001 possible gaps.

So keep a tally for each possible gap. Raising one tally is easy, but adding up all the tallies below a limit could take 40,001 steps. Blocks fix that: each block holds the count for a short run of neighbouring gaps.

The picture below uses the gaps −3 to 4. It shows what each block counts, then one read and one store.

<figure data-figure="blocks"></figure>

- **To read the count up to a position,** start at that block. Step down by the block's size until you reach 0.
- **To store a gap,** start at its position's block. Step up by the block's size until you pass the last block.

The size is the smallest power of two in the block's number, and the code gets it with `block & -block`. This set of blocks is called a Fenwick tree, or binary indexed tree.

The next picture takes the last position of the same walk, and finds its count with blocks.

<figure data-figure="count-with-blocks"></figure>

The code adds 20,001 to every gap, so that −20,000 lands at position 1.

### Why it is correct

The blocks in a read cover every position up to the limit exactly once. Only earlier positions have been stored, so the sum is the number of pairs that end at `j`. Every pair has one later position, so it is counted once.

Two details break near-misses:

- **Read before you store.** When `diff` is 0 or more, a gap is within its own limit. Storing first pairs the position with itself: `all-equal-pairs` returns 10, but the answer is 6.
- **Cap the limit at 20,000.** A gap of 20,000 with `diff` 10,000 sets a limit of 30,000, past the last block. The test `extreme-values` does this.

### Cost

Each position does one read and one store, and each touches at most 16 blocks. With V possible gaps, that is O(n log V) time and O(V) space.
