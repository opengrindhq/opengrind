You are given a string `s` made of digits, and an integer `k`.

While the length of `s` is more than `k`, play one round. In a round, cut `s` from left to right into chunks of `k` characters. The last chunk may hold fewer than `k` characters. Replace each chunk with the decimal text of the sum of its digits. Join the replacements in order to form the new `s`.

Return `s` once its length is at most `k`.

## Constraints

- `1 <= s.length <= 100`
- `2 <= k <= 100`
- `s` contains only the digits `0` to `9`.
