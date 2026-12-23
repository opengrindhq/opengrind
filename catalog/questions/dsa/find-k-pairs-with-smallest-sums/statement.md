You are given two lists of integers, `nums1` and `nums2`, each sorted from smallest to largest, and an integer `k`.

A pair is one value from `nums1` and one value from `nums2`. Its sum is the two values added together. Return the `k` pairs with the smallest sums.

<figure data-figure="question"></figure>

- Write each pair as `[u, v]`, with `u` from `nums1` and `v` from `nums2`.
- Pairs are made by position. Values may repeat, and each copy makes its own pairs, so the same `[u, v]` can appear more than once in the answer.
- Return the pairs in any order. If several pairs tie for the last place, any of them may be chosen.

## Constraints
- 1 <= nums1.length, nums2.length <= 10^5
- -10^9 <= nums1[i], nums2[i] <= 10^9
- nums1 and nums2 are sorted in non-decreasing order.
- 1 <= k <= 10^4
- k <= nums1.length * nums2.length
