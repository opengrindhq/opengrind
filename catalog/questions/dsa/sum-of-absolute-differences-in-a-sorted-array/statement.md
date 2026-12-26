You are given an array of integers `nums`, sorted from smallest to largest. Values may repeat.

For each position `i`, find the absolute difference between `nums[i]` and the value at every other position, and add them up. A value that appears several times counts once for each position it is at.

Return an array `result` where `result[i]` is the total for position `i`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^4`
- `nums[i] <= nums[i + 1]` for every `i` with a next position
