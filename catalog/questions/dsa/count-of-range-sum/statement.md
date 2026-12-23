You are given a list of integers `nums` and two integers, `lower` and `upper`. Count the stretches of `nums` whose total is from `lower` to `upper`, both included.

A stretch is one or more numbers that sit next to each other in the list. Its total is their sum. Stretches at different positions count separately, even when they hold the same numbers.

Return the count. It fits in a 32-bit signed integer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-2^31 <= nums[i] <= 2^31 - 1`
- `-10^5 <= lower <= upper <= 10^5`
