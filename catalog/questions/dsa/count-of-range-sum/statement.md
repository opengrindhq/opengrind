You are given a list of integers `nums` and two integers, `lower` and `upper`. Count the stretches of `nums` whose total lies between `lower` and `upper`, both included.

A stretch is one or more numbers that sit next to each other in the list, and its total is the sum of those numbers. Two stretches count separately when they start or end at different positions, even if their totals match.

Return how many stretches have a total between `lower` and `upper`, inclusive. The answer fits in a 32-bit signed integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `-2^31 <= nums[i] <= 2^31 - 1`
- `-10^5 <= lower <= upper <= 10^5`
