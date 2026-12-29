You are given a string `s` and an integer `k`.

A substring is a run of letters that sit next to each other in `s`. A palindrome reads the same forwards and backwards.

Choose as many substrings of `s` as you can, under these rules:

- Each chosen substring is a palindrome.
- Each one has at least `k` letters.
- No two of them share a letter of `s`. They may touch.

<figure data-figure="question"></figure>

Return how many you can choose. If no substring fits the rules, return 0.

## Constraints

- `1 <= k <= s.length <= 2000`
- `s` consists of lowercase English letters.
