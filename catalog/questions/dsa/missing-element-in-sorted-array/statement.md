You are given a list `nums` of distinct whole numbers sorted from smallest to largest, and a whole number `k`.

Start at the first value of `nums` and look upward. Every whole number above that first value which does not appear in `nums` counts as missing. Return the `k`th missing number in that upward order.

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `1 <= nums[i] <= 10^7`
- `nums` is sorted in increasing order and has no repeated values.
- `1 <= k <= 10^8`
