A string is **beautiful** when both of these hold:

- It uses only the first `k` lowercase letters.
- No part of it with 2 or more letters in a row is a palindrome, a piece that reads the same forwards and backwards.

So `abca` is beautiful, but `abba` and `cbab` are not: they contain `bb` and `bab`.

You are given a beautiful string `s` and the number `k`. Among the beautiful strings of the same length that come after `s` in dictionary order, return the first one. If there is none, return an empty string.

The picture shows the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `4 <= k <= 26`
- `s` is beautiful.
