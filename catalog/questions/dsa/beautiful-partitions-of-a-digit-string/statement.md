You are given a string `s` of digits from 1 to 9, and two integers `k` and `min_length`.

Split all of `s` into exactly `k` pieces. Each piece is a contiguous part of `s`, and the pieces do not overlap. A split is beautiful when every piece:

- has at least `min_length` digits,
- opens with a prime digit (2, 3, 5 or 7), and
- closes on a digit that is not prime (1, 4, 6, 8 or 9).

Return how many beautiful splits exist, taken modulo `10^9 + 7` because that count can grow very large.

## Constraints

- `1 <= k <= s.length <= 1000`
- `1 <= min_length <= 1000`
- `s` consists only of the digits 1 to 9
