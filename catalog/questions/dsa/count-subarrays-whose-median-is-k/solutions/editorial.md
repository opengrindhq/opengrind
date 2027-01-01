## Sort every subarray and read its median

A median depends on sorted order, but a subarray is not sorted. Take in one more value and the middle can move. So it is hard to see which subarrays have `k` in the middle.

The simplest way is to try them all. Sort each subarray, read the value at place `(size - 1) // 2`, and compare it with `k`. For an even size, that place is the left of the two middle ones.

The picture below runs this on `nums = [2, 4, 1, 3]` with `k = 3`. The grid has a cell for every subarray: the row is its start, the column its end. A median equal to `k` turns green.

<figure data-figure="every-median"></figure>

It is correct, because no subarray is skipped. But 100,000 values make about 5 billion subarrays, and each one is sorted. That is O(n³ log n) time. The sorted copy takes O(n) space.

## Turn the median into a sign total

`k` is the median when the values around it balance. We never need the sorted order to check that. We only need how many values are above `k` and how many are below.

The picture below shows four subarrays of `nums = [5, 1, 2, 4, 6, 3]` with `k = 2`. Each is sorted and lined up on `k`. Look at the last column.

<figure data-figure="around-k"></figure>

With as many values above as below, `k` is the exact middle of an odd size. With one more above, the size is even and `k` is the left middle value. Any other difference puts the median on another value.

So give each value a sign: +1 above `k`, −1 below it, and 0 for `k` itself. A subarray that holds `k` counts exactly when its signs add up to 0 or 1.

### Add up signs without walking

Keep a running total of the signs, starting from 0 before the list.

<figure data-figure="signs"></figure>

The signs of a subarray add up to the total at its end minus the total just before its start. A list of running totals like this is called prefix sums.

A subarray that holds `k` starts at `k` or before it, and ends at `k` or after it. So first go over the starts, and count how often each total comes up just before one.

<figure data-figure="left-starts"></figure>

Then go over the ends. If the total at an end is `now`, the total before the start must be `now` for a sum of 0, or `now - 1` for a sum of 1. Look up both counts and add them.

Watch the grid in the picture below. Each step settles a whole column with two lookups.

<figure data-figure="two-lookups"></figure>

### Why nothing is missed

Every subarray that holds `k` is one start paired with one end, so it is one cell of the grid. At its end, its start is already counted under the total before it. The two lookups find exactly the starts that give 0 or 1.

Both lookups matter. With only the first, `nums = [1, 2]` and `k = 1` returns 1, but the answer is 2: `[1, 2]` adds up to 1. Looking up `now + 1` in place of `now - 1` takes the right middle value. On `nums = [3, 4, 1, 2]` with `k = 4`, that returns 3, but the answer is 1.

Holding `k` matters too. In `nums = [2, 4, 1, 3]` with `k = 3`, the signs of `[2, 4]` add up to 0. It has no 3 in it, so it can't count. Starting only up to `k` and ending only from `k` leaves it out.

### Cost

One pass makes the totals, one counts the starts, and one goes over the ends. Each does constant work per value, so this is O(n) time. The totals and the counts take O(n) space.
