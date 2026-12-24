You get a list of whole numbers, `nums`, and a target, `k`. Values in the list can repeat.

In one operation, you pick two different positions whose values add up to `k`, and remove both values. A removed value can't be used again.

<figure data-figure="question"></figure>

Return the largest number of operations you can make. If no two values add up to `k`, return 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
