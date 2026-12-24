You are given a list of integers, `nums`, sorted from smallest to largest, and an integer `target`. No value in `nums` repeats.

<figure data-figure="question"></figure>

If `target` is in the list, return its index. If it is not, return the index it would have if you inserted it and kept the list sorted. Indexes start at 0, so a target bigger than every value goes at index `nums.length`.

Your method must run in O(log n) time, where n is the length of the list.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^4 <= nums[i] <= 10^4`
- `nums` holds distinct values in increasing order.
- `-10^4 <= target <= 10^4`
