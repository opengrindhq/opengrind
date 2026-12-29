You have two integer arrays, `nums1` and `nums2`, of the same length `n`. Positions are numbered from 0, and values may repeat.

You may make one swap, or none. To swap, pick a stretch: one or more positions next to each other. At every position in the stretch, `nums1` and `nums2` trade their values.

The score is the larger of the two arrays' sums after that.

<figure data-figure="question"></figure>

Return the largest score you can reach.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^4`
