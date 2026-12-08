You are given a string `s` of lowercase letters.

A substring is good when every letter that appears in it has all of its occurrences in `s` inside the substring.

Choose good substrings so that no two chosen substrings share a position. Choose as many as you can. If more than one choice gives the same count, choose the one whose substrings have the smallest total length.

Exactly one such choice exists. Return its substrings in any order.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
