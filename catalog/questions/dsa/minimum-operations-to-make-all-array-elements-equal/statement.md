You get a list `nums` of positive integers and a list `queries` of target values. Treat each target on its own. For one target, every number in `nums` must become that target, and one step changes a number by exactly 1, either up or down. Once a target is answered, the numbers go back to their original values before the next target is considered.

For each target in `queries`, return the fewest steps needed to make every number in `nums` equal to it. Return the answers in the same order as `queries`. The answers can be larger than a 32-bit signed integer.

## Constraints

- `1 <= nums.length, queries.length <= 10^5`
- `1 <= nums[i], queries[i] <= 10^9`
