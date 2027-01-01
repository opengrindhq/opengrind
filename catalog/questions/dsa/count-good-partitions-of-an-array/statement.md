You get an array `nums` of positive integers. Cut it into one or more pieces. Each piece is a run of neighbouring elements, and every element lands in exactly one piece.

A way of cutting the array is good when no value is in two different pieces. A value may repeat inside one piece. Making no cut at all, one piece holding everything, is always good.

<figure data-figure="question"></figure>

Return how many good ways there are to cut `nums`. The answer can be large, so return it modulo `1000000007`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
