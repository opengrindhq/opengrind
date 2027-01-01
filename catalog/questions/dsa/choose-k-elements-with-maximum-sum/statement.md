You are given two integer arrays of the same length, `nums1` and `nums2`, and a positive integer `k`.

Answer every position `i` on its own:

- Look at every position `j` where `nums1[j]` is strictly less than `nums1[i]`. Equal values don't count.
- From the `nums2` values at those positions, choose at most `k` with the largest possible sum.
- `answer[i]` is that sum, or `0` when no position qualifies.

<figure data-figure="question"></figure>

Return `answer`, in the order of the original positions.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^6`
- `1 <= k <= 10^5`
