You are given a list `nums` of even length. It holds the same number of positive values and negative values. Values are never zero.

Rearrange the values so that all of these hold:

- Every two neighbouring values have opposite signs.
- Values with the same sign appear in the same order as they did in `nums`.
- The rearranged list starts with a positive value.

Return the rearranged list. You may build a new list instead of changing `nums`.

## Constraints

- `2 <= nums.length <= 2 * 10^5`
- `nums.length` is even
- `1 <= |nums[i]| <= 10^5`
- `nums` has equal numbers of positive and negative values
