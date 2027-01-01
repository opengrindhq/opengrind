You are given two lists of positive integers, `nums1` and `nums2`, and a positive integer `k`.

A pair takes one position from `nums1` and one from `nums2`. The pair is good when the `nums1` number is divisible by the `nums2` number times `k`. Divisible means it divides with nothing left over.

<figure data-figure="question"></figure>

Return the number of good pairs, or 0 if there are none. A value may repeat, and each position makes its own pairs.

## Constraints

- `1 <= nums1.length, nums2.length <= 50`
- `1 <= nums1[i], nums2[j] <= 50`
- `1 <= k <= 50`
