You are given a string `s` made of digits, and an integer `k`.

While `s` is longer than `k`, play a round:

1. Cut `s` from left to right into chunks of `k` characters. The last chunk may be shorter.
2. Replace each chunk with the sum of its digits, written in full. A chunk `357` becomes `15`.
3. Join the sums in order. The result is the new `s`.

Return `s` once its length is at most `k`. If it is already that short at the start, return it as it is. Zeros at the front stay.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `2 <= k <= 100`
- `s` contains only the digits `0` to `9`.
