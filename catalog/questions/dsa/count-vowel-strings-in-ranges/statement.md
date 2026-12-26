You are given a list of lowercase words, `words`, and a list of queries, `queries`. Each query is a pair `[l, r]` of positions in `words`, counted from 0.

A word **counts** when its first letter and its last letter are both vowels. The vowels are `a`, `e`, `i`, `o` and `u`. A one-letter word counts when that letter is a vowel.

For each query, find how many words from index `l` to index `r` count, with both ends included. Return one number per query, in the order of the queries.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 10^5`
- `1 <= words[i].length <= 40`
- The total length of all words is at most `3 * 10^5`.
- `words[i]` contains only lowercase English letters.
- `1 <= queries.length <= 10^5`
- `0 <= l <= r < words.length`
