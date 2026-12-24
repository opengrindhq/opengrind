You are given a list of integers `nums` and an integer `k`.

Pick one or more numbers from `nums`, going left to right. You may skip numbers, but not too many in a row: if one pick is at position `i` and the next is at position `j`, then `j - i` must be at most `k`.

<figure data-figure="question"></figure>

Return the largest sum the picked numbers can have. You must pick at least one number, so the answer is negative when every number is.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
