You are given a list of words, `queries`, and one word, `pattern`.

A query matches if you can make it from the pattern by inserting lowercase English letters. You may insert them anywhere, including at the start and the end. You may insert any number of them, or none. You can't change, remove or reorder the pattern's own letters.

Return a list of booleans, one for each query, in the same order: `true` if the query matches, and `false` if it doesn't.

<figure data-figure="question"></figure>

Uppercase and lowercase are different letters, so `B` is not `b`. The pattern may contain lowercase letters too.

## Constraints

- `1 <= pattern.length, queries.length <= 100`
- `1 <= queries[i].length <= 100`
- `queries[i]` and `pattern` contain only uppercase and lowercase English letters.
