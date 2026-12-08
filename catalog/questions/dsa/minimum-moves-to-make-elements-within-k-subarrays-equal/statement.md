Given an array `nums` of integers and a pair of numbers `x` and `k`, you may spend moves to nudge values. A single move changes one element by exactly 1, either up or down.

Call any stretch of `x` consecutive positions a block. Blocks may sit side by side, but they must never share a position.

Your goal is a state where at least `k` such blocks each hold one repeated value. Each block may settle on its own value, so different blocks can end up with different values. Report the least number of moves needed to reach such a state.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^6 <= nums[i] <= 10^6`
- `2 <= x <= nums.length`
- `1 <= k <= 15`
- `2 <= k * x <= nums.length`
