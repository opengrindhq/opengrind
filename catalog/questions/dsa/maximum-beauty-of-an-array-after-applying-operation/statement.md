You are given a list of integers `nums` and an integer `k`.

You may change each element at most once. A change replaces `nums[i]` with any integer from `nums[i] - k` to `nums[i] + k`, both ends included.

The beauty of the list is the length of its longest subsequence of equal elements. A subsequence keeps the order of the elements but may skip any of them, so the equal elements need not be side by side.

Return the largest beauty the list can have after your changes.

<figure data-figure="question"></figure>

Values may repeat, `nums` may be in any order, and a changed value may be negative.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i], k <= 10^5`
