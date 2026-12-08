You are given a list of words `queries` and one word `pattern`. For each query, decide whether it can be produced from the pattern by inserting lowercase English letters at any places in the pattern. You may insert none, and you may insert letters at the start or the end too.

Return a list of booleans, one per query and in the same order. Each value is `true` when that query can be produced, and `false` otherwise.

## Constraints

- `1 <= pattern.length, queries.length <= 100`
- `1 <= queries[i].length <= 100`
- `queries[i]` and `pattern` consist of English letters.
