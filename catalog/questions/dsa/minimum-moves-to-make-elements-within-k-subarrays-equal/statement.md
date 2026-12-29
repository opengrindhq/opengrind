You are given a list of integers `nums` and two numbers, `x` and `k`. One move raises or lowers one number by exactly 1.

A block is `x` neighbouring positions in `nums`. A block is level when all its numbers are equal.

Make at least `k` blocks level. No two of them may share a position, though they may touch. Each block may settle on its own value.

<figure data-figure="question"></figure>

Return the fewest moves that takes. The limits below always leave room for `k` such blocks.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^6 <= nums[i] <= 10^6`
- `2 <= x <= nums.length`
- `1 <= k <= 15`
- `2 <= k * x <= nums.length`
