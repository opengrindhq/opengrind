You are given a list of integers `nums`, sorted from smallest to largest, and an integer `target`. Values can repeat.

Find every pair of positions `i < j` where `nums[i] + nums[j]` equals `target`.

<figure data-figure="question"></figure>

Return a list with one entry `[nums[i], nums[j]]` for each such pair of positions. The entries hold the values, not the positions, with the smaller value first. If the same two values appear at different positions, each pair of positions gets its own entry.

The entries can come in any order. If no pair adds up to `target`, return an empty list.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `nums` is sorted in non-decreasing order
- `-2 * 10^4 <= target <= 2 * 10^4`
- At most `10^5` pairs of positions add up to `target`
