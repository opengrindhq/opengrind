Two arrays, `nums1` and `nums2`, have the same length `n`. For each index `i`, you write either `nums1[i]` or `nums2[i]` into a new array `nums3` at position `i`. The choices at different positions do not affect each other.

Choose the values so that `nums3` contains a contiguous block of positions whose values never decrease, and make that block as long as possible.

Return the length of the longest such block.

## Constraints

- `1 <= nums1.length == nums2.length <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^9`
