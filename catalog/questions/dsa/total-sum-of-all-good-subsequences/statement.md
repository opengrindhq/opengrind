You are given an array of integers `nums`. A subsequence is good when each element in it differs by exactly 1 from the one before it, up or down. A single element is a good subsequence too.

A subsequence keeps the order of the elements it takes. It is picked by position, so equal values at different positions make different subsequences.

Find the sum of the elements of each good subsequence. Return the total of all those sums, modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
