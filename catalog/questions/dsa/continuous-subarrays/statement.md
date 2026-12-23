You receive a list of integers, `nums`.

A run is one or more values that sit next to each other in `nums`, with none skipped. A run counts when no two values in it differ by more than 2. A single value always counts.

Return how many runs count. Two runs are different when they start or end at different positions, even if their values match.

The answer can be too large for a 32-bit integer.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
