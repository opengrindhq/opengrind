You get two lists of integers, `nums1` and `nums2`. Choose some values from each, the same number from both and at least one. Values may be skipped, but the chosen ones keep their order. Such a choice is called a subsequence.

Pair the chosen values in order: the first with the first, the second with the second, and so on. Multiply each pair and add up the products. This sum is the dot product of the two choices.

<figure data-figure="question"></figure>

Return the largest dot product you can reach. It may be negative.

## Constraints

- `1 <= nums1.length, nums2.length <= 500`
- `-1000 <= nums1[i], nums2[i] <= 1000`
