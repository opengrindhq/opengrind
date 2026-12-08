You are given an array `nums` of `n` positive integers. You may make any number of moves. In one move, pick two different positions `i` and `j`. Let `a` be the value at `i` and `b` the value at `j`, both taken before the move. Then the value at `i` becomes `a AND b`, and the value at `j` becomes `a OR b`, where AND and OR are bitwise operations.

After making any number of moves, pick exactly `k` positions and add up the squares of their values.

Return the largest sum you can get, taken modulo `10^9 + 7`.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
