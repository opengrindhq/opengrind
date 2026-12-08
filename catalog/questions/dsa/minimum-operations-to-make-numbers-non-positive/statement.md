You have a list of integers `nums` and two integers `x` and `y`, where `x` is greater than `y`.

In one operation, pick one index `i`. Subtract `x` from `nums[i]`, and subtract `y` from every other element. You can repeat operations, and the same index can be picked again each time.

Return the fewest operations needed so that every element is less than or equal to zero. If every element already is, return 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^4`
- `0 <= y < x <= 10^4`
