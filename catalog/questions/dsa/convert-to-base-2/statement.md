Given an integer `n`, write it in base `-2`. The result is a string made only of the digits `0` and `1`.

Count the digits from the right, starting at 0. The digit in place `k` is worth `(-2)^k`. So the string `101` stands for `1 * 4 + 0 * (-2) + 1 * 1`, which is `5`. Every whole number from `0` up has exactly one such string with no leading zeros.

Return the string for `n`, with no leading zeros. The answer for `0` is `"0"`.

## Constraints

- `0 <= n <= 10^9`
