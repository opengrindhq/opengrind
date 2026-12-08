You are given two lists of whole numbers, `nums1` and `nums2`, of the same length `n`, and a whole number `k`.

Choose exactly `k` positions. Your score is the sum of the chosen values from `nums1`, multiplied by the smallest `nums2` value among those same positions. The chosen positions can be any `k` of the `n` positions. They do not need to be next to each other.

Return the largest score you can get.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `1 <= k <= n`
- `0 <= nums1[i], nums2[i] <= 10^5`
