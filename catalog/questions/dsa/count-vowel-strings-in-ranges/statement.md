You are given a list of lowercase words, `words`, and a list of queries. Each query is a pair `[l, r]` of indices into `words`.

A word is counted when both its first letter and its last letter are vowels. The vowels are `a`, `e`, `i`, `o` and `u`. A one-letter word counts when that letter is a vowel.

For each query, count the counted words from index `l` to index `r`, both included. Return one count per query, in the same order as the queries.

## Constraints

- `1 <= words.length <= 10^5`
- `1 <= words[i].length <= 40`
- The total length of all words is at most `3 * 10^5`.
- `words[i]` contains only lowercase English letters.
- `1 <= queries.length <= 10^5`
- `0 <= l <= r < words.length`
