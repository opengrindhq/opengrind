You are given two integer lists, `nums1` and `nums2`, of the same length. In one swap, you pick an index `i` and exchange `nums1[i]` with `nums2[i]`.

Return the fewest swaps that make both lists strictly increasing. In a strictly increasing list, every number is greater than the one before it.

<figure data-figure="question"></figure>

The input always has an answer. If both lists are already strictly increasing, return `0`.

## Constraints

- `2 <= nums1.length <= 10^5`
- `nums2.length == nums1.length`
- `0 <= nums1[i], nums2[i] <= 2 * 10^5`
