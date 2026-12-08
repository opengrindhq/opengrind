You are given a list of integers `nums` (negative values are allowed) and an integer `k`. Split `nums` into exactly `k` parts. Each part is a run of neighbouring numbers, every number belongs to exactly one part, and no part is empty.

The value of a part is its sum, minus its smallest number, plus its largest number.

Return the largest total value the parts can have together, over all ways to split `nums` into `k` parts.

## Constraints

- `1 <= k <= nums.length <= 100`
- `-1000 <= nums[i] <= 1000`
