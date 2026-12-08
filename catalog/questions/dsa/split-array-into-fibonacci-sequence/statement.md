You are given a string `num` made only of digits. Cut it into consecutive pieces, and read each piece as a whole number. The numbers must form a chain: every number from the third onward is the sum of the two numbers before it.

Each piece must follow these rules:

- It is a whole number below `2^31`.
- It has no leading zero, unless it is exactly `0`.

The chain must have at least three numbers, and the pieces must use up the whole string, in order.

Return one such chain as a list of numbers. If no cut works, return an empty list.

## Constraints

- `1 <= num.length <= 200`
- `num` contains only digits.
