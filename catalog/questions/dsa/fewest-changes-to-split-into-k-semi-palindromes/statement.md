You are given a string `s` of lowercase letters and an integer `k`.

Cut `s` into exactly `k` pieces. Each piece is one or more letters in a row, and together the pieces make up all of `s` in order. You may change letters of a piece into other lowercase letters, one at a time, so that the piece becomes a semi-palindrome.

<figure data-figure="question"></figure>

Return the fewest letters you must change in total, over all ways to cut `s`.

A string of length `L` is a **semi-palindrome** when you can pick a number `d` that passes both tests:

- `d` divides `L`, and `1 <= d < L`.
- Split the letters into `d` groups, taking every `d`-th letter: group `g` holds the letters at positions `g`, `g + d`, `g + 2d` and so on, for `g` from `0` to `d - 1`. Every group reads the same forwards and backwards.

For example, `abcabc` is not a palindrome, and with `d = 3` its groups are `aa`, `bb` and `cc`, so it is a semi-palindrome. A string of one letter has no such `d`, so it is never a semi-palindrome.

## Constraints

- `2 <= s.length <= 200`
- `s` contains only lowercase English letters.
- `1 <= k` and `2 * k <= s.length`, so an answer always exists.
