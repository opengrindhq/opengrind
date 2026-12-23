You are given two lists of integers, `nums1` and `nums2`, of the same length `n`, and an integer `k`. Values may repeat.

Choose exactly `k` different positions. They do not need to be next to each other. Your score is the sum of the `nums1` values at those positions, multiplied by the smallest `nums2` value at those positions.

<figure data-figure="question"></figure>

Return the largest score you can get.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `1 <= k <= n`
- `0 <= nums1[i], nums2[i] <= 10^5`
