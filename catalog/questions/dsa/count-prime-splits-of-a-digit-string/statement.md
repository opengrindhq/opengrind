You are given a string `s` of decimal digits. Cut it into consecutive pieces, using every digit in order, so that every piece is a prime number written without a leading zero.

`0` and `1` are not prime, so neither can be a piece. One piece may be the whole string.

<figure data-figure="question"></figure>

Two ways to cut are different when the cuts fall in different places. Return how many ways there are, or `0` if there are none.

## Constraints

- `1 <= s.length <= 12`
- `s` contains only the digits `0` to `9`
