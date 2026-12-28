You get an array `nums` and an integer `k`. A **part** is one or more numbers that sit next to each other in `nums`. Numbers may repeat. A part's value is the bitwise OR of all its numbers: a bit is 1 when at least one of the numbers has a 1 there.

A part's distance is how far its value is from `k`, above or below: `|k - value|`.

Return the smallest distance over all parts. It is 0 when some part's value is exactly `k`.

The picture below shows the fourth example, with each number in binary.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
