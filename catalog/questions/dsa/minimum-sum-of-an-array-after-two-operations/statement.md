You are given a list of integers `nums` and three integers `k`, `op1` and `op2`. None of them is negative. You may change the values in `nums` with two kinds of move:

- **Halve.** Replace a value with half of it, rounded up. You can do this at most `op1` times in all, and at most once on each value.
- **Subtract.** Take `k` away from a value that is at least `k` at that moment. You can do this at most `op2` times in all, and at most once on each value.

One value may get both moves, in either order.

Return the smallest possible sum of `nums`. You don't have to use every move, or any.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 10^5`
- `0 <= k <= 10^5`
- `0 <= op1, op2 <= nums.length`
