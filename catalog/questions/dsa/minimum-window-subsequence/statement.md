Given two strings `s1` and `s2`, find the shortest piece of `s1` that holds `s2` as a subsequence. A subsequence keeps the letters of `s2` in their original order, with any other letters allowed between them.

A piece is a run of letters that sit next to each other in `s1`. If several pieces are equally short, return the one that starts furthest left.

If no piece of `s1` holds `s2` as a subsequence, return the empty string `""`.

## Constraints

- `1 <= s1.length <= 2 * 10^4`
- `1 <= s2.length <= 100`
- `s1` and `s2` contain only lowercase English letters.
