You are given a string `s` of lowercase letters.

A substring is good when no letter in it also appears outside it. So if it holds one copy of a letter, it holds every copy of that letter in `s`.

<figure data-figure="question"></figure>

Choose good substrings so that no two of them share a position. Substrings that only touch are fine.

Choose as many as you can. If several choices give the same count, take the one with the smallest total length. There is exactly one such choice.

Return its substrings in any order.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
