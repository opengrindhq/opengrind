You are given a list of integers `nums`, which may be negative, and an integer `k`. Split `nums` into exactly `k` parts. Each part is a run of neighbouring numbers, every number belongs to exactly one part, and no part is empty.

The value of a part is its sum, minus its smallest number, plus its largest number. So a part with one number is worth that number.

<figure data-figure="question"></figure>

Return the largest total value the `k` parts can have together.

## Constraints

- `1 <= k <= nums.length <= 100`
- `-1000 <= nums[i] <= 1000`
