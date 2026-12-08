You are given a list of positive integers `nums` and a number `k`. Your score starts at 0. You must make exactly `k` moves. In each move, pick one position, add its current value to your score, and replace that value with the value divided by three, rounded up to the next whole number. So a value of 4 becomes 2, and a value of 6 becomes 2.

Return the highest score you can reach after exactly `k` moves.

## Constraints

- `1 <= nums.length, k <= 10^5`
- `1 <= nums[i] <= 10^9`
