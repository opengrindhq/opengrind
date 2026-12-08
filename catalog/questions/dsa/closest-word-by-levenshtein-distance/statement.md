Each word, and the query, uses only the lowercase letters `a` to `z`. The distance between two words is the fewest single-letter steps needed to turn one into the other. One step inserts a letter, deletes a letter, or replaces one letter with another.

You are given a query and a list of candidate words. Pick the candidate whose distance to the query is smallest. If two or more candidates share that smallest distance, return the lexicographically smallest of them. The list may contain repeated words.

## Constraints

- `0 <= query.length <= 20`
- `1 <= words.length <= 1000`
- `0 <= words[i].length <= 20`
- Every word uses only the lowercase letters `a` to `z`.
