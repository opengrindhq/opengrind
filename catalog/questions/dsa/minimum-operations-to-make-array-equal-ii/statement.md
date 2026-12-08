You have two lists of whole numbers, `nums1` and `nums2`, with the same length `n`, and a whole number `k`.

One move picks two different positions `i` and `j` in `nums1`. It adds `k` to `nums1[i]` and subtracts `k` from `nums1[j]`.

You may make as many moves as you like, and values may go below zero along the way.

Return the fewest moves that make `nums1` equal to `nums2` at every position. If that cannot be done, return -1.

## Constraints

- `n` is the length of both lists, and `2 <= n <= 10^5`
- `0 <= nums1[i] <= 10^9` and `0 <= nums2[i] <= 10^9`
- `0 <= k <= 10^5`
