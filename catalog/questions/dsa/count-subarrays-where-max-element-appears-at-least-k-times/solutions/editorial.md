## Check every subarray

What's hard here: a long list has billions of subarrays, so we can't afford to look at each one. Looking at each one is still the place to start.

First find the largest value of the whole list. We call each number equal to it a copy. Then fix a start, move the end one number at a time, and count the copies. Every end where the count is `k` or more gives one subarray to count.

The picture below runs this on `[4, 4, 9, 1, 9, 9, 2, 9, 3]` with `k = 2`. The largest value is 9. The grid has a cell for every subarray: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-subarray"></figure>

No subarray is skipped, so the count is right. But 100,000 numbers have about 5 billion subarrays, which is too slow. A list of `n` numbers takes O(n²) time and O(1) space.

Now look down a column of the grid instead of along a row. The green cells always sit together at the top.

## Track where the largest value sits

A column is one end. The question becomes: how many starts work for this end?

The insight: walk back from the end and count the copies you meet. The position of the k-th one is the last start that works. We call it the k-th newest copy.

So keep a list, `positions`, of where the copies sit. At each end:

1. If the number is a copy, add its position to `positions`.
2. If there are fewer than `k` copies so far, add nothing.
3. Otherwise read the k-th entry from the back of `positions`. If it is `p`, the starts from 0 to `p` all work. Add `p + 1`.

In the picture below, each step settles a whole column. Watch the purple position: the green cells reach down to exactly that row.

<figure data-figure="copy-positions"></figure>

The first four columns add nothing. The rest add 3, 5, 5, 6 and 6, which makes 25. At the 2 no copy arrives, so the purple position doesn't move and the same starts work again.

This is a form of the sliding window technique: the last start that works only ever moves forward.

### Why nothing is missed

Start at `p` or before it, and the `k` newest copies are all inside. Start after `p`, and at most `k - 1` are left. So in each column we count exactly the subarrays that qualify. Every subarray has one end, so it is judged once.

### Two traps

**Leaving out the start on the copy.** Positions 0 to `p` are `p + 1` starts, not `p`. The picture below leaves out the `+ 1` on five 7s with `k = 3`. It loses one subarray in every column that counts, and returns 3 instead of 6.

<figure data-figure="start-left-out"></figure>

**Counting any repeated value.** On `[2, 2, 2, 9]` with `k = 3`, the three 2s look like enough. But the largest value is 9, and it appears once. The answer is 0.

### Cost

Finding the largest value is one pass. The second pass does constant work for each number, so the time is O(n). `positions` can hold every number when all are equal, so the space is O(n).

With 100,000 equal numbers and `k = 1`, every subarray counts: 5,000,050,000 of them. That is past 32 bits, so keep the total in a 64-bit integer.
