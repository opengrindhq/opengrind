You get an array `nums` of positive integers. Pick four indices `p`, `q`, `r` and `s` with `p < q < r < s`. The four picked values form a special subsequence when both of these hold:

- The product of the values at `p` and `r` equals the product of the values at `q` and `s`.
- Each pair of neighbouring picks has at least one index between them, so `q - p`, `r - q` and `s - r` are all more than 1.

Return how many special subsequences there are. Two choices of indices count as different even when their values match.

## Constraints

- `7 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
