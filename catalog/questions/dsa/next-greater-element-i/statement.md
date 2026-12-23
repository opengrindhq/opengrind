You are given two lists of integers, `nums1` and `nums2`. No value repeats within a list, and every value in `nums1` also appears in `nums2`.

For each value in `nums1`, find it in `nums2`. Its answer is the first larger value to its right in `nums2`. If no value to its right is larger, the answer is `-1`.

<figure data-figure="question"></figure>

Return the answers as a list, in the order of `nums1`.

## Constraints

- `1 <= nums1.length <= nums2.length <= 1000`
- `0 <= nums1[i], nums2[i] <= 10^4`
