A license key is a string `s` of letters, digits and dashes. Its dashes may be in any place, even side by side or at the ends. You are also given an integer `k`.

Remove the old dashes and split the remaining characters, in the same order, into blocks:

- Every block after the first has exactly `k` characters.
- The first block may be shorter, but it has at least one character and at most `k`.
- One dash joins each block to the next.
- Every letter is uppercase.

Return the reformatted key. If `s` has no letters or digits, return an empty string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only English letters, digits and dashes `-`
- `1 <= k <= 10^4`
