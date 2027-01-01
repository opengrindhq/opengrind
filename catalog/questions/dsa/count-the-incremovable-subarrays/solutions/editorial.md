## Check every removal

One removal is easy to check. The hard part is how many there are: any start `i`, with any end `j` at or after it.

The simplest way tries them all. Build the array that is left without positions `i` to `j`, and check that each value is above the one before.

The picture below runs this on `nums = [2, 4, 5, 1, 3, 6, 8]`. The grid has one cell for each removal: its row is the start, its column the end. Watch where the green cells sit in each row.

<figure data-figure="every-cut"></figure>

It is correct, because nothing is skipped. But an array of 100,000 values has about 5 billion removals, and checking one can take a full pass. That is O(n³) time, which is far too slow. The array of kept values takes O(n) space.

## Two pointers over the kept front and back

In every row, the green cells run to the right edge. If one end works, each later end works too: it keeps less of a rising list, and that still rises. So a row needs only its first end that works. All the ends from there on can be counted at once.

### What can be kept

A removal keeps a front and a back. Each must rise on its own. So find the longest rising run at the front, and the longest one at the back. The picture below grows both, and crosses out the removals each one rules out.

<figure data-figure="rising-ends"></figure>

If the front run covers the whole array, every removal works. The answer is then `n × (n + 1) / 2`, and we stop there.

### Where the two parts meet

A rising front and a rising back are not enough. The last value in front must also be below the first value behind. If it isn't, move the end `j` right, which drops that value from the back.

Now take the next start. It keeps one more value in front, and that value is higher than the last. An end that failed for the shorter front fails again, so `j` never has to move left.

The picture below runs this. Watch the brace over the removed part: neither of its ends ever moves left.

<figure data-figure="first-end"></figure>

The four starts give 5, 4, 3 and 3 removals, which add up to 15. At the last start, `j` stayed where it was, because the 6 behind it is already above 5.

Moving two positions along the same array like this is called two pointers.

### Why nothing is missed

Every start up to the end of the front run, plus one, gets its own step. Later starts keep a drop in front, so none of them works. For each start, `j` stops at the first end that works, and every end after it counts. When `j` reaches the last position, nothing is kept behind, so there is nothing left to compare.

"Strictly" matters in all three comparisons: the front run, the back run and where they meet. On `nums = [1, 1, 1]`, accepting equal neighbours returns 6. The answer is 3.

### Cost

Finding the two runs takes at most one pass each. In the main loop, `i` and `j` only move right, at most `n` positions each. So the time is O(n). Only a few positions and the count are stored, so the space is O(1).

The count can pass 5 billion, so it needs a 64-bit integer in C++ and Java.
