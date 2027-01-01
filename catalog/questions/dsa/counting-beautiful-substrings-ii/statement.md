You are given a string `s` of lowercase letters and a positive integer `k`. The letters `a`, `e`, `i`, `o` and `u` are vowels. Every other letter is a consonant.

A substring is one or more neighbouring letters of `s`. It is beautiful when both of these hold:

- It has as many vowels as consonants.
- Its number of vowels times its number of consonants is a multiple of `k`.

Return how many substrings of `s` are beautiful. Two substrings at different positions count separately, even when their letters are the same.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 5 * 10^4`
- `1 <= k <= 1000`
- `s` consists of only lowercase English letters.
