You get a string `s` and a number `k`. Cut `s` into blocks of `2k` letters, starting from the first letter. In each block, reverse the first `k` letters and leave the rest where they are.

<figure data-figure="question"></figure>

The last block may be shorter than `2k`:

- If it has at least `k` letters, reverse its first `k` and leave the rest.
- If it has fewer than `k` letters, reverse all of them.

Return the new string.

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only lowercase English letters.
- `1 <= k <= 10^4`
