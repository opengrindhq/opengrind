You are given a string `word` made of lowercase English letters and a whole number `k` that is zero or more.

The vowels are `a`, `e`, `i`, `o` and `u`. Every other letter is a consonant.

Count the substrings of `word` that contain each of the five vowels at least once and contain exactly `k` consonants. A substring is a run of letters that sit next to each other in `word`.

The count can be larger than a 32-bit integer.

## Constraints

- `5 <= word.length <= 2 * 10^5`
- `word` consists only of lowercase English letters
- `0 <= k <= word.length - 5`
