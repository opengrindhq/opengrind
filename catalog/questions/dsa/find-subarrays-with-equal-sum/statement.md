You are given a list of integers, `nums`. Take any two values that sit side by side, `nums[i]` and `nums[i + 1]`, and call them a pair.

Decide whether two different pairs have the same sum. Return `true` if they do, and `false` if every pair has its own sum.

Two pairs are different when they start at different positions, even if their values are the same. They may share a value: in `7, -3, 4`, the pairs are `7, -3` and `-3, 4`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 1000`
- `-10^9 <= nums[i] <= 10^9`
