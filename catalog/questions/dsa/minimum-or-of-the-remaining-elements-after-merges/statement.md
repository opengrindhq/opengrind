You get an array `nums` and a number `k`. In one merge, you pick two neighbouring values and replace them with a single value: their bitwise AND. You may make at most `k` merges, and a merged value can be merged again.

Return the smallest possible bitwise OR of the values left at the end.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] < 2^30`
- `0 <= k < nums.length`
