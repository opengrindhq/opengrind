You are given an array `nums` of positive integers. Values may repeat.

First, you may raise elements. Each element either keeps its value or goes up by exactly 1, and you choose separately for each one.

Then pick one or more elements, from any positions. Sorted from smallest to largest, their final values must go up by exactly 1 each time. So 2, 3, 4 is allowed, but 2, 3, 5 and 6, 6, 7 are not.

Return the largest number of elements you can pick.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
