You are given a list of strings, `patterns`, and a string, `word`.

A pattern is in the word when its letters appear there side by side, in the same order. It may start at any position.

Return how many of the patterns are in the word. A pattern listed twice counts twice if it is in the word. Each listing adds at most one, however often the word repeats the pattern. A pattern can be longer than the word, and then it is not in it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= patterns.length <= 100`
- `1 <= patterns[i].length <= 100`
- `1 <= word.length <= 100`
- `patterns[i]` and `word` contain only lowercase English letters.
