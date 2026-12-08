You are given two arrays, `nums1` and `nums2`, of the same length `n`. Each array holds every value from `0` to `n - 1` exactly once, in its own order.

Call three distinct values a, b and c a good triplet when they keep the same left-to-right order in both arrays. That means a comes before b, and b comes before c, in `nums1`, and also a comes before b, and b comes before c, in `nums2`.

Return the number of good triplets. Each set of three values counts once.

## Constraints

- `3 <= nums1.length <= 10^5`
- `nums1.length == nums2.length`
- Each array is a permutation of the values from `0` to `n - 1`.
