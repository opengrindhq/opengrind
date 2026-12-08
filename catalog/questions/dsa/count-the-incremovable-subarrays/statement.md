The input is a 0-indexed array `nums` whose entries are all positive integers.

Remove one contiguous, non-empty part of `nums`. The removed part is incremovable if the elements left over, in their original order, are strictly increasing. An empty leftover counts as strictly increasing.

Return the number of incremovable parts of `nums`. Two parts count as different when they cover different positions, even if their values match.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
