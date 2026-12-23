You are given a list of integers `nums` and an integer `target`. Put a plus or a minus sign in front of every number, then add up the signed numbers.

Return how many sign choices give a total equal to `target`. If none does, return `0`.

<figure data-figure="question"></figure>

Each position gets its own sign, so equal numbers in different positions are signed separately. A zero can take either sign, and the two signs count as two different choices.

## Constraints

- `1 <= nums.length <= 20`
- `0 <= nums[i] <= 1000`
- `0 <= sum(nums) <= 1000`
- `-1000 <= target <= 1000`
