You are given a list `nums` of positive integers, which may repeat, and an integer `k`. You may make any number of moves, including none.

In one move, choose two different positions `i` and `j`. Let `a` be the value at `i` and `b` the value at `j`, both before the move. The value at `i` becomes `a AND b`, and the value at `j` becomes `a OR b`. Both operations are bitwise: they work on the binary digits of the two numbers.

After your moves, pick exactly `k` positions and add up the squares of their values.

<figure data-figure="question"></figure>

Return the largest sum you can get, modulo `10^9 + 7`. Find the largest true sum first, and take the remainder only at the end.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
