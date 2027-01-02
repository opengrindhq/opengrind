You are given a string `s` of lowercase letters and a positive integer `k`.

The vowels are `a`, `e`, `i`, `o` and `u`. Every other letter, `y` included, is a consonant.

A substring is a non-empty run of neighbouring letters. It is beautiful when both of these hold:

- It has as many vowels as consonants.
- The number of vowels times the number of consonants is divisible by `k`.

Return how many substrings of `s` are beautiful. Equal substrings at different positions count separately.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 1000`
- `1 <= k <= 1000`
- `s` consists of lowercase English letters.
