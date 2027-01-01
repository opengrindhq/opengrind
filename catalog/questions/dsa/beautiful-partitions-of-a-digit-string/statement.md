You are given a string `s` of digits from 1 to 9, and two integers `k` and `min_length`.

Cut `s` into exactly `k` pieces. The pieces keep their order and use every digit once. A split is beautiful when every piece:

- has at least `min_length` digits,
- opens with a prime digit (2, 3, 5 or 7), and
- closes on a digit that is not prime (1, 4, 6, 8 or 9).

<figure data-figure="question"></figure>

Return how many beautiful splits there are, modulo `10^9 + 7`, because the count can be very large. Return 0 if there are none.

## Constraints

- `1 <= k <= s.length <= 1000`
- `1 <= min_length <= 1000`
- `s` consists only of the digits 1 to 9
