## Check every subsequence

A longest increasing subsequence may skip numbers, and many of them can share the same length. We have to count all of them, not find one.

The plain way is to try every choice of positions. Keep the choices whose numbers strictly increase. Track the longest length seen, and how many choices reach it.

This is correct, since every subsequence is one of the choices. But `n` numbers give 2ⁿ choices, and `n` can be 2,000. Checking one takes up to `n` steps, so the time is O(2ⁿ · n). The space is O(n), for the choice being checked.

## Compare with earlier positions

Call an increasing subsequence a rising run. Every run ends at some position, so group the runs by where they end. For each position, keep two facts:

- `length`: the longest rising run that ends there
- `ways`: how many runs of that length end there

A number can come right after any earlier, strictly smaller number. The longest run here extends the longest of those by one. If several of them tie for the longest, each leads to different runs, so their ways add up. With no earlier smaller number, the run is the number alone: length 1, ways 1.

The picture below fills both rows for the fourth example. Watch which ways turn green. Only numbers that tie for the longest length are added.

<figure data-figure="length-and-ways"></figure>

The longest run may end in several places, so the last step adds the ways at each of them.

### Why it is right

Take any longest run ending at position `i`. Without its last number, it is a longest run ending at the earlier number it came from. So it was already counted there, once. Two runs with different positions either end differently or come through different positions, so nothing is counted twice.

### The traps

The common slip is to keep the ways of only one number when several tie. The picture below runs that rule on the first example. Watch the red ways, which never reach the answer.

<figure data-figure="lost-tie"></figure>

The other slip is letting equal numbers follow each other. On `[7, 7, 7]` that gives one run of length 3. The right answer is three runs of length 1.

### The cost

Each number looks at every number before it, about n²/2 pairs, so the time is O(n²). The space is O(n), for the two rows.

## Fenwick tree over values

Each number asks the same thing: among all smaller values so far, what is the longest length, and how many ways reach it? Scanning the earlier numbers answers that slowly.

So store the facts by value instead of by position. Sort the distinct values and give each a rank, from 1. The smaller values are then the ranks below, which sit side by side.

Now cut the ranks into blocks, and let each block keep the longest length inside it, with its ways. This is a Fenwick tree. The picture below shows which ranks each block covers, and how a read or a change finds its blocks. In code, the number of ranks a block covers is `i & -i`.

<figure data-figure="blocks"></figure>

For each number, read the blocks below its rank. They never overlap, so the longest length wins and ties add their ways, as before. Then give them to every block that covers the number's rank: a longer length takes over, an equal one adds its ways.

The picture below runs this on the fourth example. Compare each number's length and ways with the first picture: they are the same.

<figure data-figure="counts-in-blocks"></figure>

Reading only the ranks below leaves out equal numbers. The two 6s share a rank, so their ways add up in the same blocks. At the end, a read of all the ranks gives the answer.

### The cost

A read or a change touches at most about log₂ n blocks. With the sort, the time is O(n log n). The space is O(n), for the ranks and the blocks.
