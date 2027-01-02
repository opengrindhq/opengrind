You are given a list `nums` made only of `0`s and `1`s, and an integer `k`. In one move, you swap the values at two neighbouring positions.

<figure data-figure="question"></figure>

Return the fewest moves needed so that some `k` ones stand side by side, with no zero between them. If they already do, return `0`.

## Constraints

- `1 <= nums.length <= 10^5`
- Each `nums[i]` is `0` or `1`.
- `1 <= k <= sum(nums)`, so the list always holds at least `k` ones.
