You get two lists of positive integers, `nums` and `nums_divide`. Either list can hold repeated values, and they can come in any order.

You may delete values from `nums`, but at least one must stay. Return the fewest deletions after which the smallest value left in `nums` divides every number in `nums_divide`. If no way of deleting achieves this, return `-1`.

A value `x` divides `y` when `y % x == 0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(nums) <= 10^5`
- `1 <= len(nums_divide) <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= nums_divide[i] <= 10^9`
