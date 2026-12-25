You have a pile of numbers given as the list `nums`, where `nums[0]` is the top. You must make exactly `k` moves. In each move you do one of these:

- If the pile is not empty, take the top number off and set it aside.
- If any numbers are set aside, put one of them back on top of the pile. You may choose any of them.

Return the largest number that can be on top of the pile after exactly `k` moves. If the pile must be empty after `k` moves, return `-1`. Numbers may repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
