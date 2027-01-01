## Check every pair

Every value of `nums1` may have several partners in `nums2`. We want the farthest one, and we don't know where it is.

The simplest way is to look at all of them. For each `i`, try every `j` from `i` on, and remember the last one where `nums2[j]` is at least `nums1[i]`. Its distance is `farthest - i`. Keep the largest distance over all `i`.

The picture below runs this on the fourth example. Each cell of the grid is one pair, and the number in it is its distance. The answer is the largest number in a blue or green cell.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the answer is right. But two arrays of 100,000 values make about 5 billion pairs. With `n` values in `nums1` and `m` in `nums2`, that is O(n × m) time and O(1) space. It is too slow.

## One pointer that only moves forward

Look at where the valid pairs stop in each row. The order of the two arrays tells us two things:

- **Along a row,** the values of `nums2` never go up. Once one is too small, the rest are too small as well. So the row can stop at its first failed check.
- **Down the rows,** the values of `nums1` never go up. A value of `nums2` that was big enough for one row is big enough for the next. So the next row can start where this one stopped.

That means one position `j` serves every row, and it never moves back. Moving a position in each array this way is called two pointers.

For each `i`, move `j` right while `nums2[j]` is at least `nums1[i]`. It stops one past the farthest partner, so the distance is `j - 1 - i`. If `j` is still before `i`, move it up to `i` first, since a partner can't be earlier than that.

Watch the last row in the picture below. Its grey pairs are valid, but nobody checks them.

<figure data-figure="walk"></figure>

### Why nothing is missed

When `j` stops, every value before it is at least `nums1[i]`, and every value from it on is smaller. So `j - 1` is the farthest partner `i` can have. If `j` stops at the end of `nums2`, the last position is the farthest partner.

A row may have no valid pair, as with 60 in the picture. Then `j` stops at `i` itself, and the distance comes out as -1. It can't replace `best`, which starts at 0.

Stopping at the first partner is the usual mistake. On `nums1 = [3]`, `nums2 = [5, 4, 3]`, the first partner of 3 is at position 0. That gives 0, but the answer is 2, from the partner at position 2.

### Cost

`j` only moves right, so it passes each value of `nums2` at most once. Each `i` adds at most one failed check. That is O(n + m) time. We store a few positions and the best distance, so it is O(1) space.

Searching each row by halves also works, because the valid pairs of a row sit together at its start. That takes O(n log m) time. When the arrays are about the same length, the walk is faster and no harder to write.
