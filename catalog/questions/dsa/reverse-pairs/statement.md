You are given a list of integers, `nums`. Each may be negative, and values may repeat.

Take two positions `i` and `j`, with `i` before `j`. They form a **reverse pair** when `nums[i]` is strictly more than twice `nums[j]`.

<figure data-figure="question"></figure>

Return how many reverse pairs the list has. If it has none, return 0.

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `-2^31 <= nums[i] <= 2^31 - 1`
