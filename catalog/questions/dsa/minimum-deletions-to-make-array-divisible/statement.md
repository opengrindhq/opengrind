You get two lists of positive integers, `nums` and `nums_divide`. You may delete any number of elements from `nums`, but at least one element must remain, because an empty list has no smallest element. Nothing else changes.

Return the fewest deletions that leave `nums` in a state where its smallest remaining element divides every element of `nums_divide`. A value `x` divides `y` when `y % x == 0`. If no way of deleting can do this, return `-1`.

## Constraints

- `1 <= len(nums) <= 10^5`
- `1 <= len(nums_divide) <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= nums_divide[i] <= 10^9`
