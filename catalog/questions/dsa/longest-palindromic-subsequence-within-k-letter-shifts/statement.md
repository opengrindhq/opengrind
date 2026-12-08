You are given a string `s` of lowercase letters and an integer `k`.

A single move shifts one letter to its neighbour in the alphabet, either the letter just before it or just after it. The alphabet wraps around, so `a` and `z` are neighbours. Each move costs one operation.

Find the length of the longest palindromic subsequence you can make from `s` using at most `k` operations in total. A subsequence keeps the order of the letters it takes but may skip any letters. A palindrome reads the same forwards and backwards. Letters you skip are left alone and cost nothing.

Return that length.

## Constraints

- `1 <= s.length <= 200`
- `1 <= k <= 200`
- `s` consists of only lowercase English letters.
