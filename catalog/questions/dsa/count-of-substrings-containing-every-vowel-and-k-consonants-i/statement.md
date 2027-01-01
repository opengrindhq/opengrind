You are given a string `word` of lowercase English letters and a non-negative integer `k`.

The vowels are `a`, `e`, `i`, `o` and `u`. Every other letter is a consonant.

Count the substrings of `word` that contain each of the five vowels at least once and contain exactly `k` consonants. A substring is a run of letters that stays in order with no gaps. Substrings at different positions count separately, even when they read the same.

<figure data-figure="question"></figure>

Return that count. If no substring fits, return 0.

## Constraints

- `5 <= word.length <= 250`
- `word` consists only of lowercase English letters.
- `0 <= k <= word.length - 5`
