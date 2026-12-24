You are given an array `nums` of positive integers and a positive integer `x`. Values may repeat.

In one operation, you take the first or the last value of the array. It is removed from the array and subtracted from `x`. The next operation works on the array that is left.

<figure data-figure="question"></figure>

Return the fewest operations that bring `x` to exactly 0. If it can't be done, return -1.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^4`
- `1 <= x <= 10^9`
