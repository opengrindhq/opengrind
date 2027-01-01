You are given two arrays of positive integers, `nums1` and `nums2`. Both are non-increasing: no value is larger than the one before it. Values may repeat, and the arrays may differ in length.

Choose a position `i` in `nums1` and a position `j` in `nums2`, both counted from 0. The pair is valid when `i <= j` and `nums1[i] <= nums2[j]`. Its distance is `j - i`.

<figure data-figure="question"></figure>

Return the largest distance of any valid pair. If no pair is valid, return `0`.

## Constraints

- `1 <= nums1.length, nums2.length <= 10^5`
- `1 <= nums1[i], nums2[j] <= 10^5`
- Both `nums1` and `nums2` are non-increasing.
