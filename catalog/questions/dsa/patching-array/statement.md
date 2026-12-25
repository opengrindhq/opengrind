You are given a list `nums` of positive integers, sorted in non-decreasing order, and a positive integer `n`.

You may add positive integers of your choice to the list. The goal is that every integer from 1 to `n` is the sum of one or more numbers in the list. Each number in the list may be used at most once in a sum. If a value appears twice, both copies may be used.

Return the fewest numbers you must add. If the list already reaches the goal, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^4`
- `nums` is sorted in non-decreasing order.
- `1 <= n <= 2^31 - 1`
