You are given a list of integers `nums` and two integers, `k` and `limit`.

A subsequence is any of the numbers, at least one, in the order they stand in `nums`. Its alternating sum adds its 1st number, subtracts its 2nd, adds its 3rd, and so on. Its product is all its numbers multiplied together, so a subsequence that holds a 0 has product 0.

Look at every subsequence whose alternating sum is exactly `k` and whose product is at most `limit`. Return the largest product among them, or `-1` if there are none.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 150`
- `0 <= nums[i] <= 12`, and numbers may repeat
- `-10^5 <= k <= 10^5`
- `1 <= limit <= 5000`
