You are given an array of positive integers `nums`. Values may repeat.

The greatest proper divisor of `x` is the largest divisor of `x` that is smaller than `x`. In one operation, pick any element `x` and replace it with `x` divided by its greatest proper divisor. For example, 8 becomes 8 / 4 = 2. The number 1 has no proper divisor, so you can't pick it.

<figure data-figure="question"></figure>

You may use any number of operations, on any elements, and pick the same element more than once. Return the fewest operations that make the array non-decreasing, meaning each element is at most the one after it. If that is impossible, return `-1`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
