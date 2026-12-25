You are given a list `nums` of digits, each from `0` to `9`.

Play rounds until one digit is left. In a round, add every pair of neighbours and keep only the last digit of each sum: the sum modulo `10`. These new digits, in the same order, are the list for the next round. So every round makes the list one digit shorter.

<figure data-figure="question"></figure>

Return the digit that is left. If the list starts with one digit, that digit is the answer.

## Constraints

- `1 <= nums.length <= 10^3`
- `0 <= nums[i] <= 9`
