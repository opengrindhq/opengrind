Take every pair of positions `i < j` in `nums`. The gap of a pair is the absolute difference of its two values. Put the gaps of all the pairs in order from smallest to largest. A gap that several pairs share is listed once for each pair.

Return the `k`-th gap in that order, counting from 1.

## Constraints

- `2 <= nums.length <= 10^4`
- `0 <= nums[i] <= 10^6`
- `1 <= k <= nums.length * (nums.length - 1) / 2`
