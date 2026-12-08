You are given a list `nums` of positive integers, sorted in non-decreasing order, and a positive integer `n`.

You may add new positive integers to the list, in any position. Each number in the list may be used at most once in a sum. Your goal is for every whole number from 1 to `n`, inclusive, to be the sum of one or more numbers in the list.

Return the fewest numbers you must add to reach that goal.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^4`
- `nums` is sorted in non-decreasing order.
- `1 <= n <= 2^31 - 1`
