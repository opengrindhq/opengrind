You are given `nums`, a list of positive integers with an even length. Numbers may repeat.

You play turns, starting with turn 1, until no numbers are left. On turn `i`, pick any two numbers still left, `x` and `y`. You score `i × gcd(x, y)`, where the gcd is the greatest common divisor, the largest number that divides both. Then both numbers are removed.

Return the largest total score you can earn.

<figure data-figure="question"></figure>

## Constraints

- `nums.length` is even, with `2 <= nums.length <= 14`
- `1 <= nums[i] <= 10^6`
