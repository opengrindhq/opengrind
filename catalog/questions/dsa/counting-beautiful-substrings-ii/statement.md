You are given a string `s` of lowercase letters and a positive integer `k`. The letters `a`, `e`, `i`, `o` and `u` are vowels, and every other letter is a consonant.

A non-empty substring is beautiful when it has the same number of vowels and consonants, and the product of those two counts is a multiple of `k`. A substring is a run of neighbouring characters of `s`. Two substrings count as different when they start or end at different positions, even if their letters match.

Return the number of beautiful substrings of `s`.

## Constraints

- `1 <= s.length <= 5 * 10^4`
- `1 <= k <= 1000`
- `s` consists of only lowercase English letters.
