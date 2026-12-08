You get two arrays of integers, `nums1` and `nums2`. The dot product of two lists of the same length is the sum of their pairwise products.

Choose a non-empty subsequence of `nums1` and a non-empty subsequence of `nums2`, both with the same length. A subsequence keeps the original order of its values but may skip any of them. Pair the chosen values in order: the first with the first, the second with the second, and so on. The score is the dot product of the two chosen lists.

Return the largest score you can reach.

## Constraints

- `1 <= nums1.length, nums2.length <= 500`
- `-1000 <= nums1[i], nums2[i] <= 1000`
