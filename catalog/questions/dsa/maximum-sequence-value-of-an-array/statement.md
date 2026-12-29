You are given an array of integers `nums` and a positive integer `k`. Values may repeat.

Pick exactly `2 * k` elements of `nums`, and keep them in the order they have in `nums`. They don't have to be next to each other. Each position can be picked at most once.

The first `k` picked elements are the first half. The other `k` are the second half. The value of the pick is the bitwise OR of the first half, XOR the bitwise OR of the second half.

Return the largest value that any pick can have.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 400`
- `1 <= nums[i] < 128`
- `1 <= k`
- `2 * k <= nums.length`
