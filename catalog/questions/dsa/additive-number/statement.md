Cut a string of digits `num` from left to right into a sequence of numbers. Use every digit, in order. The string is additive when some way to cut it follows these rules:

- The sequence has at least three numbers.
- Each number after the first two is the sum of the two numbers just before it.
- No number has a leading zero, so `03` is not allowed. The number `0` on its own is.

Return `true` if `num` is additive, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num.length <= 35`
- `num` contains only the digits `0` to `9`.
