You are given `nums`, a list of positive integers with an even length. You will pair the numbers up over several turns, one pair per turn. Turn 1 is the first turn, turn 2 the second, and so on.

On turn `i`, pick two numbers that are still left, `x` and `y`. You earn `i` times the greatest common divisor of `x` and `y`, and both numbers are removed. Every number is removed on exactly one turn.

Return the largest total score you can earn.

## Constraints

- `nums.length` is even, with `2 <= nums.length <= 14`
- `1 <= nums[i] <= 10^6`
