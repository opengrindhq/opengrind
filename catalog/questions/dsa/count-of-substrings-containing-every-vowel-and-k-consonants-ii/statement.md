You are given a string `word` made of lowercase English letters and an integer `k`, zero or more.

The vowels are `a`, `e`, `i`, `o` and `u`. Every other letter is a consonant.

Return how many substrings of `word` contain each of the five vowels at least once and exactly `k` consonants. A substring is a run of letters that sit next to each other in `word`. The same letters at another position count again.

If no substring fits, return 0.

The count can be larger than a 32-bit integer.

<figure data-figure="question"></figure>

## Constraints

- `5 <= word.length <= 2 * 10^5`
- `word` consists only of lowercase English letters
- `0 <= k <= word.length - 5`
