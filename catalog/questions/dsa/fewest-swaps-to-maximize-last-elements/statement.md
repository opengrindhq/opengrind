You are given two arrays of equal length `n`, `nums1` and `nums2`. In one operation, you choose an index and swap the two values at that index, one from each array.

You may perform any number of operations, including none. You need two conditions to hold at the end:

- `nums1[n - 1]` is the largest value in `nums1`.
- `nums2[n - 1]` is the largest value in `nums2`.

Return the fewest operations that make both conditions true, or `-1` if it is impossible.

## Constraints

- `1 <= n == nums1.length == nums2.length <= 1000`
- `1 <= nums1[i] <= 10^9`
- `1 <= nums2[i] <= 10^9`
