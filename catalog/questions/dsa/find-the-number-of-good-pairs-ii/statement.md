You are given two lists of integers, `nums1` of length `n` and `nums2` of length `m`, and a positive integer `k`.

A pair of positions `(i, j)` is good when `nums1[i]` is divisible by `nums2[j] * k`. Positions start at 0, and every position makes its own pair, so repeated values count separately.

<figure data-figure="question"></figure>

Return the number of good pairs. It can be larger than a 32-bit integer holds.

## Constraints

- `1 <= n, m <= 10^5`
- `1 <= nums1[i], nums2[j] <= 10^6`
- `1 <= k <= 10^3`
