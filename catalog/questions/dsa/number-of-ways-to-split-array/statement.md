You get a list `nums` of `n` integers. You can cut it in two after any position `i` except the last. The left part is `nums[0]` through `nums[i]`, and the right part is every number after that. So both parts hold at least one number, and `0 <= i < n - 1`.

A cut is good when the sum of the left part is at least the sum of the right part.

<figure data-figure="question"></figure>

Return how many good cuts there are.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^5 <= nums[i] <= 10^5`
