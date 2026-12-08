You get a string `s` and a list of queries. Each query is `[left, right, k]`. Positions count from 0, and the part of `s` that a query names is the letters from position `left` to position `right`, both included.

For each query, rearrange the letters of that part in any order, then change up to `k` of its letters to any lowercase letters. The query is true if the part can then read the same forwards and backwards, and false otherwise.

Return one boolean per query, in the same order. Every query starts again from the original `s`, so no query affects another.

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `0 <= left <= right < s.length` for every query
- `0 <= k <= s.length` for every query
- `s` has only lowercase English letters
