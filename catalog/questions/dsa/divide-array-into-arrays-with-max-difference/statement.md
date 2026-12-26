You are given a list of positive integers `nums`, whose length is a multiple of 3, and a positive integer `k`. Values may repeat.

Split `nums` into groups of three, so that every item is in exactly one group. In each group, the largest value minus the smallest must be **at most `k`**.

Return the groups. They can be in any order, and so can the values inside a group. If more than one split works, return any of them. If no split works, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `n == nums.length`
- `3 <= n <= 10^5`, and `n` is a multiple of 3
- `1 <= nums[i] <= 10^5`
- `1 <= k <= 10^5`
