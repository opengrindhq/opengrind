You get an array of positive integers, `nums`. Values may repeat. For each number, pick an integer. A pick can be positive, negative or zero. Multiply each number by its pick, then add up all the products.

<figure data-figure="question"></figure>

The array is good when some choice of picks makes the total exactly 1. Return `true` if `nums` is good, and `false` otherwise.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
