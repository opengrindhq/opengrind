You receive a list of integers, `nums`, and an integer, `limit`.

A run is one or more numbers that sit next to each other in `nums`, with none skipped. A run fits when its largest number minus its smallest is at most `limit`.

Return the length of the longest run that fits. A single number always fits, so the answer is at least 1.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= limit <= 10^9`
