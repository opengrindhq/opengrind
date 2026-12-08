Call a string of digits additive when its digits can be cut, left to right with nothing skipped, into a sequence of numbers that follows these rules:

- The sequence has at least three numbers.
- Each number after the first two is the sum of the two numbers just before it.

Return `true` if `num` can be cut this way, and `false` otherwise. Every digit must be used, in order.

Numbers can't have leading zeros: a number such as `03` is not allowed. The number `0` on its own is allowed.

## Constraints

- `1 <= num.length <= 35`
- `num` contains only the digits `0` to `9`.
