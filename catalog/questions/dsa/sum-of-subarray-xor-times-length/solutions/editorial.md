## Try every run

An XOR can go up or down as a subarray grows. In `[3, 1, 3, 2]`, the first value gives 3, the first two give 2, and the first three give 1. So we can't guess a subarray's XOR from its size, or skip one because it looks small.

The simplest way is to visit them all. Pick a start, then take in one value at a time. The XOR so far carries over, so each new subarray costs one XOR and one multiplication.

The picture below runs this on `[3, 1, 3, 2]`. The grid has one cell for every subarray: the row is its start, the column its end.

<figure data-figure="every-subarray"></figure>

It is correct, because no subarray is skipped. But 5,000 values have about 12.5 million subarrays. That is O(n²) time and O(1) space. To do better, we must fill a whole column of the grid at once.

## Count each bit with running XOR values

Think of a cut as a gap between two values. Cut 0 is before the first value, and cut `j` is after the first `j` values. Each cut holds the XOR of everything before it. This running XOR is called a prefix XOR.

A value XORed with itself is 0. So XORing the two cuts around a subarray cancels the values they share, and leaves the subarray's XOR. Its length is the difference of the two cut numbers.

XOR also treats each bit alone. The picture below takes one subarray apart.

<figure data-figure="two-cuts"></figure>

This is the insight: a subarray's XOR has a bit exactly when its two cuts differ in that bit. So we can add up one bit at a time. For each pair of cuts that differ in a bit, add their distance times what the bit is worth.

Now walk the cuts, taking each one as the end. Say the bit here is 1. Every earlier cut with a 0 in that bit is a start that counts. If there are `starts` of them, each has length `j` minus its own cut number. Together the lengths are `starts × j - start_sum`, where `start_sum` is their cut numbers added up.

So two notes are enough for each bit and each side: how many cuts had it, and the sum of their numbers. In the code these are `count` and `index_sum`.

The picture below runs this on the same array. Watch cut 4: it adds 6 and 10. That is 16, the same as the last column of the first grid.

<figure data-figure="bit-walk"></figure>

### Why nothing is missed

Every subarray has one end cut and one start cut before it. When we reach the end, the start is already in the notes. So each subarray is counted once for each bit its XOR has, and those bits add back up to the XOR.

Cut 0 must be in the notes before the walk starts. Without it, every subarray that begins at the first value is lost. On `[3, 1]` that returns 1, but the answer is 8.

The loop must also reach every bit. The largest value is 1000, so it needs ten bits. Stopping at nine drops the bit worth 512, and `[512]` returns 0.

### Cost

Each of the `n` values does constant work for ten bits, so this is O(n) time. The notes are four numbers for each bit, whatever the length of the array, so it is O(1) space.
