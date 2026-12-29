You get a list of integers `nums` and an integer `k`. Cut `nums` into one or more pieces. Each piece is a run of neighbouring values with at least one value in it, and every value belongs to exactly one piece.

The price of a piece is `k` plus the number of its values that appear more than once in that piece. Every copy counts: in `[2, 2, 3, 2]` the three 2s count and the 3 doesn't, so the price is `k + 3`.

The cost of a way to cut is the sum of the prices of its pieces. Return the least cost over all the ways. The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] < nums.length`
- `1 <= k <= 10^9`
