You are given a binary string `binary`, made only of the characters `0` and `1`.

You may apply two moves, in any order and as many times as you like:

- Replace a `00` pair with `10`.
- Replace a `10` pair with `01`.

Return the largest string you can reach. Every string you can reach has the same length, so the larger one is the one with the greater binary value.

## Constraints

- `1 <= binary.length <= 10^5`
- `binary` contains only `0` and `1`.
