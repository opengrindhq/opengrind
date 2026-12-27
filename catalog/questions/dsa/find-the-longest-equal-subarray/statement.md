You are given a list of positive integers `nums` and an integer `k`.

You may delete up to `k` elements from `nums`. The elements left keep their order and close up, so the neighbours of a deleted element become neighbours.

Return the length of the longest run of equal elements, side by side, that you can get this way. Deleted elements don't count towards the length.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= nums.length`
- `0 <= k <= nums.length`
