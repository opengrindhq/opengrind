You get a string `s` and a list of queries. Each query is `[left, right, k]`. It asks about one part of `s`: the letters from position `left` to position `right`, both included. Positions count from 0.

For each query, you may rearrange the letters of the part in any order. Then you may change up to `k` of them, each to any lowercase letter. The query is `true` if the part can then read the same forwards and backwards, and `false` if it can't.

Return one boolean per query, in the same order. Every query starts from the original `s`, so no query affects another.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `0 <= left <= right < s.length` for every query
- `0 <= k <= s.length` for every query
- `s` has only lowercase English letters
