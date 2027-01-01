You are given two lists of integers, `nums1` and `nums2`, of the same length, and an integer `diff`. Count the pairs of positions `(i, j)` with `i < j` for which this holds:

`(nums1[i] - nums2[i]) - (nums1[j] - nums2[j]) <= diff`

<figure data-figure="question"></figure>

Return how many pairs count. Positions start at 0. Values can repeat, and `diff` can be negative. The count may not fit in a 32-bit integer.

## Constraints

- `n == nums1.length == nums2.length`
- `2 <= n <= 10^5`
- `-10^4 <= nums1[i], nums2[i] <= 10^4`
- `-10^4 <= diff <= 10^4`
