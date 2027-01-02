You have an array of integers `nums` and a target integer `k`.

Do this exactly once:

- Pick one block of neighbouring positions. It can be a single position or the whole array.
- Pick any integer `x`, and add it to every value in the block. It may be negative or zero.

<figure data-figure="question"></figure>

Return the largest number of positions that can hold `k` afterwards.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 50`
- `1 <= k <= 50`
