You get a list `nums` of positive integers. Count the groups of four positions `a`, `b`, `c` and `d` where `a < b < c < d` and `nums[a] + nums[b] + nums[c]` equals `nums[d]`.

<figure data-figure="question"></figure>

Two groups are different when their positions differ, even if the numbers in them match. Return how many groups there are, or 0 when there are none. Positions start at 0.

## Constraints

- `4 <= nums.length <= 50`
- `1 <= nums[i] <= 100`
