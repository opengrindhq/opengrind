You get two strings, `s1` and `s2`, of the same length `n`. Each one uses only lowercase English letters.

A move picks two positions `i` and `j` in one string, with `i` before `j` and an even gap between them (`j - i` is even). It then swaps the two letters at those positions. You may make as many moves as you like, on either string, in any order.

Return `true` if some sequence of moves makes `s1` equal to `s2`, and `false` otherwise.

## Constraints

- `s1.length == s2.length == n`
- `1 <= n <= 10^5`
- `s1` and `s2` contain only lowercase English letters
