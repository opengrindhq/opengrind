Values sit on a circle. `nums[i]` is the value at position `i`, and position `n - 1` is next to position `0`.

Choose some positions. Chosen positions that touch each other form a run. Every run has one or two positions, never three or more, and at most one run has two positions.

Return the largest total of the chosen values. Choosing nothing is allowed.

## Constraints

- `3 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^4`
