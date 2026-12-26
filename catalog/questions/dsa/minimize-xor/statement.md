You are given two positive integers, `num1` and `num2`. A set bit is a 1 in a number's binary form.

Find the positive integer `x` that meets both conditions:

1. `x` has exactly as many set bits as `num2`.
2. `x ^ num1`, the bitwise XOR of `x` and `num1`, is as small as possible.

Return `x`. There is always exactly one answer: two different values of `x` never give the same XOR with `num1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num1, num2 <= 10^9`
