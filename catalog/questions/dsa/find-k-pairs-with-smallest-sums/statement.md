You have two lists of integers, nums1 and nums2, each sorted from smallest to largest. A pair takes one value from nums1 and one value from nums2. Its sum is the two values added together.

Given k, return the k pairs with the smallest sums. Write each pair as a list [u, v], where u comes from nums1 and v comes from nums2. Pairs are formed by position, so a value that appears twice in a list gives pairs that count separately. The pairs may come back in any order. If several pairs share the same sum, any of them may be chosen.

## Constraints
- 1 <= nums1.length, nums2.length <= 10^5
- -10^9 <= nums1[i], nums2[i] <= 10^9
- nums1 and nums2 are sorted in non-decreasing order.
- 1 <= k <= 10^4
- k <= nums1.length * nums2.length
