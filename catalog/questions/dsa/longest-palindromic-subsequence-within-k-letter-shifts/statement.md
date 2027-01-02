You are given a string `s` of lowercase letters and an integer `k`.

One operation shifts one letter to a neighbour in the alphabet, the letter just before it or just after it. The alphabet wraps around, so `a` and `z` are neighbours.

Use at most `k` operations in total, then take a subsequence of `s` that is a palindrome. Return the length of the longest one you can get.

A subsequence keeps its letters in order but may skip any of them. A palindrome reads the same forwards and backwards. A single letter counts as one.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 200`
- `1 <= k <= 200`
- `s` consists of only lowercase English letters.
