You have two lists of whole numbers, `nums1` and `nums2`, of the same length, and a limit `x`.

Every second, each value in `nums1` grows by the matching value in `nums2`. Right after that growth, you may reset one value of your choice to zero. At most one value can be reset each second, and you may skip resetting in any second.

Return the fewest seconds after which the sum of `nums1` is at most `x`, or -1 if no number of seconds makes that possible. If the sum is already at most `x` before any second passes, the answer is 0.

## Constraints

- `1 <= nums1.length <= 10^3`
- `nums1.length == nums2.length`
- `1 <= nums1[i] <= 10^3`
- `0 <= nums2[i] <= 10^3`
- `0 <= x <= 10^6`
