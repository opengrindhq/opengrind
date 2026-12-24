You are given two arrays of integers, `nums1` and `nums2`. Return the length of the longest subarray that appears in both.

A subarray is a run of values that sit side by side in an array. For example, `[6, 8]` is a subarray of `[2, 6, 8, 3]`, but `[2, 8]` is not. The shared subarray may start at a different position in each array.

<figure data-figure="question"></figure>

A value may appear more than once in an array. If the two arrays share no value, return `0`.

## Constraints

- `1 <= nums1.length, nums2.length <= 1000`
- `0 <= nums1[i], nums2[i] <= 100`
