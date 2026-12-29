You have two lists of whole numbers, `nums1` and `nums2`, of the same length `n`, and a whole number `k`.

One move picks two different positions `i` and `j`. It adds `k` to `nums1[i]` and subtracts `k` from `nums1[j]`.

You may make as many moves as you like. Values may go below zero along the way.

Return the fewest moves that make `nums1` equal to `nums2` at every position. If no moves can do that, return -1.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `0 <= nums1[i], nums2[i] <= 10^9`
- `0 <= k <= 10^5`
- Values may repeat, in either list.
