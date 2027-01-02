You are given two integer arrays, `nums1` and `nums2`, of the same length `n`. Build a new array `nums3` of length `n`: at each index `i`, take either `nums1[i]` or `nums2[i]`. Each index is a free choice.

A run is a block of neighbouring positions in `nums3` whose values never go down from left to right. Equal neighbours are allowed.

Choose the values so that the longest run is as long as possible, and return its length.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums1.length == nums2.length <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^9`
