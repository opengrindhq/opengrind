You are given a list of integers `nums`. In one move, you take one number out of its place and put it at the right end of the list. The other numbers keep their order.

A prefix sum is the total of the list's first few numbers: the first one, the first two, and so on up to the whole list.

Return the fewest moves after which no prefix sum is negative. A prefix sum of 0 is fine.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- The sum of the whole list is at least 0, so there is always an answer.
