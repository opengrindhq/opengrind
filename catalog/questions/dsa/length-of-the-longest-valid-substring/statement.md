You get a string `word` and a list of strings `forbidden`. A stretch of `word` is valid when none of the forbidden strings appears inside it.

A stretch is a run of consecutive letters of `word`, with no letters skipped. Return the length of the longest valid stretch. If every letter of `word` is forbidden, the answer is 0.

## Constraints

- `1 <= word.length <= 10^5`
- `word` has only lowercase English letters.
- `1 <= forbidden.length <= 10^5`
- `1 <= forbidden[i].length <= 10`
- Each `forbidden[i]` has only lowercase English letters.
