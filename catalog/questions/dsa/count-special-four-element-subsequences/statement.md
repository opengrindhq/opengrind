You get an array `nums` of positive integers. Pick four indices `p`, `q`, `r` and `s`, with `p < q < r < s`. The choice is special when both rules hold:

- The products match: `nums[p] * nums[r] == nums[q] * nums[s]`.
- Each pick leaves at least one index unused before the next, so `q - p`, `r - q` and `s - r` are all greater than 1.

Return how many special choices there are. Two choices count as different when any index differs, even if their values are the same. If there are none, return 0.

The picture shows one special choice from the last example: 2 × 2 equals 4 × 1.

<figure data-figure="question"></figure>

## Constraints

- `7 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
