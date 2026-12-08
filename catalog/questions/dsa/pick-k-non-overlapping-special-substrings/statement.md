You get a string `s` of lowercase letters and a number `k`. Decide whether you can pick `k` pieces of `s` that do not overlap. A piece is a non-empty run of consecutive letters of `s`.

A piece is special when every letter that shows up in it appears only inside that piece. The piece must also be shorter than the whole string.

Return `true` if you can pick `k` non-overlapping special pieces, and `false` otherwise. Picking zero pieces is always possible.

## Constraints

- `2 <= s.length <= 5 * 10^4`
- `0 <= k <= 26`
- `s` contains only lowercase English letters.
