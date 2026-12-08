Two positive integers `num1` and `num2` are provided.

Determine a positive integer `x` satisfying two conditions:
1. The count of set bits (1s in binary representation) in `x` equals the count of set bits in `num2`.
2. The bitwise XOR value `x ^ num1` is as small as possible.

Return the value of `x`. Exactly one `x` reaches the smallest value, because `x ^ num1` fixes `x`.

## Constraints

- `1 <= num1, num2 <= 10^9`
