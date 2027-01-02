Values sit on a circle. `nums[i]` is the value at position `i`, and position `n - 1` is next to position `0`.

Choose some positions. Chosen positions next to each other form a run. Every run has one or two positions, never three or more. At most one run has two positions.

<figure data-figure="question"></figure>

Return the largest total of the chosen values. Choosing nothing is allowed, and gives 0.

## Constraints

- `3 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^4`
- Values may repeat.
