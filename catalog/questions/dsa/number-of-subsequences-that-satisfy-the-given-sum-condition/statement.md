You are given a list of integers, `nums`, and an integer `target`.

A subsequence is any non-empty choice of positions in `nums`, kept in their original order. It is good when its smallest number plus its largest number is at most `target`. If it holds one number, that number is both the smallest and the largest, so it counts twice.

<figure data-figure="question"></figure>

Return how many good subsequences there are, modulo `10^9 + 7`. If there are none, return `0`.

Values can repeat. Equal values at different positions make different subsequences.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `1 <= target <= 10^6`
