You are given a list `nums` of positive integers. Each value is a target on a number line. You are also given a step size `space`.

A machine is seeded with one of the targets, say `x`. Once seeded, it destroys `x` itself, then `x + space`, then `x + 2 * space`, and so on. Every target it reaches is destroyed. Two targets with the same value are two separate targets, so both are destroyed when the machine reaches that value.

Choose the seed that destroys the largest number of targets. Among all seeds that tie for the largest number, return the smallest seed value.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= space <= 10^9`
