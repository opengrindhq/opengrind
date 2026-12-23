You are given a list of integers `nums`. Treat it as a ring: after the last value comes the first one again.

For each position, search forward around the ring for the first value strictly greater than the value there. Return these values as a list, in position order. If no value in the ring is greater, that position's answer is `-1`.

<figure data-figure="question"></figure>

Values can repeat, and an equal value is not greater. A real answer can also be `-1`, since values can be negative.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^9 <= nums[i] <= 10^9`
