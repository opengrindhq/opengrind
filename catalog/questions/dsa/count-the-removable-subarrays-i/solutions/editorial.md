## Try every removal

Taking values out can mend a list that falls. It can also leave two values side by side that never met before. So each removal has to be checked on what it leaves.

The simplest way is to try them all. Pick a first value and a last value to take out. Join the rest, and walk through it to see that each value is bigger than the one before.

The picture below does this on `[2, 5, 4, 1, 3, 6]`. Each cell of the grid is one removal. Its row is the first value taken out, and its column is the last. Watch which rows end up fully crossed out.

<figure data-figure="every-removal"></figure>

Nine removals work. The last three rows fail completely, because they all keep 2, 5, 4 on the left. We found the same fall again and again.

There are about n²/2 removals, and each check walks up to n values. That is O(n³) time. Building what is left takes O(n) space.

## Longest rising ends, then test each removal

A removal leaves at most two pieces: a start of the list and an end of the list. Each piece must rise on its own. So we only need to know how far the list rises from each end, and one scan from each side tells us.

- The left end that rises is the longest increasing prefix. Here it is 2, 5, so `p = 2` values.
- The right end that rises is the longest increasing suffix. Here it is 1, 3, 6, which starts at index `s = 3`.

What stays on the left must fit inside the first. What stays on the right must fit inside the second. That strikes out whole rows and columns of the grid before we test a single removal.

One thing is left to check: the join, where the two pieces meet. Both pieces already rise, so only their two touching values can break the list. That is one comparison, `nums[l - 1] < nums[r + 1]`.

The picture below first grows the two ends, under the brackets. Then it fills the cells that are still blank, one row at a time.

<figure data-figure="rising-ends"></figure>

The rows add 4, 3 and 2, so the count is 9, the same as before.

### Why it is right

Every removal the scans strike out keeps a fall inside one piece, so it can't work. For the others, each piece rises. The joined list then rises exactly when the join does. So no removal is missed, and none is counted wrongly.

Checking only the two pieces is the common mistake. On `[3, 1, 2]`, taking out the 1 leaves 3 and 2. Each is fine alone, but together they fall. Without the join check the code returns 5, and the answer is 4.

The join exists only when both sides keep something. A removal that starts at index 0 or ends at the last index leaves one piece or none, so there is nothing to compare. The code tests `l == 0` and `r == n - 1` first for this reason.

The first index taken out can be as large as `p`. Then the whole rising left end stays.

### Cost

The two scans take O(n) time. Then there are at most about n²/2 removals, each tested with one comparison, so the total is O(n²) time. Only a few numbers are stored, so it is O(1) space. With at most 50 values, that is at most 1,275 removals.
