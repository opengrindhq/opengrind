You get a string `word` and a list of strings `forbidden`. A stretch of `word` is a run of neighbouring letters, with none skipped. It is valid when no forbidden string appears inside it.

Return the length of the longest valid stretch. If every letter of `word` is forbidden on its own, return 0.

<figure data-figure="question"></figure>

The same string may appear in `forbidden` more than once.

## Constraints

- `1 <= word.length <= 10^5`
- `word` has only lowercase English letters.
- `1 <= forbidden.length <= 10^5`
- `1 <= forbidden[i].length <= 10`
- Each `forbidden[i]` has only lowercase English letters.
