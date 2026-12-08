You are given two lists of whole numbers, `nums1` and `nums2`, of the same length. Position `i` in `nums1` faces position `i` in `nums2`. Position `i` is a win when `nums1[i]` is bigger than `nums2[i]`. The number of wins is the advantage of `nums1` over `nums2`.

Return a rearrangement of `nums1` with the largest possible advantage over `nums2`. Keep `nums2` in its original order. If several rearrangements do the job, any of them is accepted.

## Constraints

- `1 <= nums1.length <= 10^5`
- `nums2.length == nums1.length`
- `0 <= nums1[i], nums2[i] <= 10^9`
