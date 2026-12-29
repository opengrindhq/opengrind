You are given a list `nums` of positive integers and a step size `space`. Each integer is a target standing at that value on a number line. Several targets may stand at the same value.

<figure data-figure="question"></figure>

A machine is seeded with the value of one target, say `x`. It destroys every target at `x`, then at `x + space`, then at `x + 2 * space`, and so on. It never moves down the line, so a target below `x` is safe.

Return the seed that destroys the most targets. If several seeds tie for the most, return the smallest of them.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= space <= 10^9`
