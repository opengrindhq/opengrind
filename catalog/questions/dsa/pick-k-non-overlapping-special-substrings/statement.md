You are given a string `s` of lowercase letters and an integer `k`.

A piece is a non-empty run of consecutive letters of `s`. A piece is special when both of these hold:

- No letter in it also appears outside it. So if it holds one copy of a letter, it holds every copy of that letter in `s`.
- It is shorter than the whole string.

<figure data-figure="question"></figure>

Return `true` if you can pick `k` special pieces so that no two of them share a position. Otherwise return `false`. Pieces that only touch are fine.

Picking zero pieces is always possible, so `k = 0` gives `true`.

## Constraints

- `2 <= s.length <= 5 * 10^4`
- `0 <= k <= 26`
- `s` contains only lowercase English letters.
