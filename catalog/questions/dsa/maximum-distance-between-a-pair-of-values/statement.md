You are given two arrays of positive whole numbers, `nums1` and `nums2`. Both arrays are non-increasing: every value is at least the value after it.

Positions count from 0. Choose a position `i` in `nums1` and a position `j` in `nums2`, with `i` not after `j`. The choice is acceptable when `nums1[i]` does not exceed `nums2[j]`. Its spread is `j - i`.

Return the widest spread of any acceptable choice. If no choice is acceptable, return `0`.

## Constraints

- `1 <= nums1.length, nums2.length <= 10^5`
- `1 <= nums1[i], nums2[j] <= 10^5`
- Both `nums1` and `nums2` are non-increasing.
