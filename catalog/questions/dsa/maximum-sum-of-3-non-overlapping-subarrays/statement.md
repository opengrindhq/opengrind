Given a list `nums` and a window length `k`, choose three windows of `k` consecutive numbers each. No two windows may share a position. The total of the numbers in the three windows should be as large as possible.

<figure data-figure="question"></figure>

Return the starting positions of the three windows, counted from 0, in increasing order. If several choices give the largest total, return the one that is smallest in dictionary order, which compares the first start position first.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= nums[i] < 2^16`
- `1 <= k <= floor(nums.length / 3)`
