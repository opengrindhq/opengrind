You are given an array of positive integers `nums`.

The greatest proper divisor of `x` is the largest divisor of `x` that is smaller than `x`. In one operation you pick any element `x` and replace it with `x` divided by its greatest proper divisor. The number 1 has no proper divisor, so it can't be operated on.

You may run operations as many times as you like, on any elements. Return the fewest operations that leave the array non-decreasing, meaning each element is at most the element after it. If no number of operations can do that, return `-1`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
