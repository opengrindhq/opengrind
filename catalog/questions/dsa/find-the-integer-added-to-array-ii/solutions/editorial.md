## Try every pair of deletions

Two things are unknown: which two values to delete, and which integer to add. Trying every mix of both would be a lot of work.

One of them comes for free. Adding the same integer to every value keeps their order. So the smallest value left must become the smallest value of `nums2`. Once we choose the two deletions, only one shift is possible: the smallest of `nums2` minus the smallest value left.

So sort both lists and try every pair of deletions. For each pair, work out the shift, add it to what is left, and compare with `nums2`. Keep the smallest shift that works.

The picture below runs this on the fourth example. Watch the shifts that fill the grid.

<figure data-figure="every-deletion"></figure>

This is correct, because no pair is skipped. But 200 values make 19,900 pairs, and each comparison walks the whole list. That is O(n³) time, and O(n) space for the sorted copies and the values left.

## Sort, then match three candidate shifts

Look at the grid again. Six pairs gave only three different shifts. With more values there are far more pairs, but still at most three shifts.

The reason is the smallest value left. In sorted order, the first value may survive. If it is deleted, the second may be the smallest left. If both are deleted, it is the third. It can't be the fourth, because that would take three deletions.

The picture below lines up each of the three with the smallest value of `nums2`.

<figure data-figure="three-starts"></figure>

Now we need a quick way to check one shift, without choosing the deletions first. Walk through sorted `nums1` and add the shift to each value. Keep a marker on the value `nums2` needs next. If the shifted value equals it, match the two and move the marker on. If not, leave that value out.

Walking two sorted lists together like this is called two pointers. The picture below checks all three shifts. Watch which values are left without a match.

<figure data-figure="walk"></figure>

The shift works when all of `nums2` is matched. Then exactly two values of `nums1` are left over, because `nums2` is two shorter. Those are the two deletions.

### Why the check is right

Take a shifted value that isn't the one needed next. If it is smaller, it matches nothing, because everything still needed is larger. If it is larger, the needed value is missing for good, because later values are at least as large. The marker then never moves again, and the shift fails.

With repeated values, any equal copy will do, so matching the first one is safe.

### The smallest shift, not the first

Several shifts can work. The first start gives the largest shift, because it is the smallest value of `nums1`. On the fourth example, returning the first shift that works gives 10, but the answer is 9.

Taking the smallest of the three without checking is wrong too. For `nums1 = [1, 2, 3, 8]` and `nums2 = [4, 5]`, that gives 1. Adding 1 never makes a 5, so the answer is 2.

The code also passes over a shift that isn't smaller than the best so far. This happens when the first values of `nums1` are equal, since they give the same shift.

### Cost

Sorting takes O(n log n) time. Each of the three checks is one pass, so together they take O(n). The total is O(n log n) time. The sorted copies take O(n) space.
