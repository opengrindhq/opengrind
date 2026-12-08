Given two arrays `nums1` and `nums2`, both of length `n`, plus an integer `diff`, count the position pairs `(i, j)` with `i < j` for which this holds:

`(nums1[i] - nums2[i]) - (nums1[j] - nums2[j]) <= diff`

Positions start at 0. Return how many pairs qualify. The count may not fit in a 32-bit integer.

## Constraints

- `n == nums1.length == nums2.length`
- `2 <= n <= 10^5`
- `-10^4 <= nums1[i], nums2[i] <= 10^4`
- `-10^4 <= diff <= 10^4`
