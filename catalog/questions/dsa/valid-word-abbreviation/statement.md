A word can be shortened by cutting out some of its letters. Pick several runs of letters, each at least one letter long. Runs cannot touch each other. Replace each run with its length written in digits. The digits must not start with `0`.

Digits that sit next to each other in the abbreviation are read as one number.

Given `word` and `abbr`, return `true` if `abbr` can be made from `word` this way, and `false` otherwise.

## Constraints

- `1 <= len(word) <= 20`
- `word` contains only lowercase letters.
- `1 <= len(abbr) <= 10`
- `abbr` contains only lowercase letters and digits.
- Every number in `abbr` fits in a 32-bit signed integer.
