Consider a binary string `s` with `n` characters. A `1` is an active section, and a `0` is an inactive one.

A trade has two steps. First, pick a maximal block of `1`s that has a `0` on each side, and turn every `1` in it into `0`. Then pick a maximal block of `0`s that has a `1` on each side, and turn every `0` in it into `1`. A trade is optional, and at most one trade can be made for each query.

You are given queries `[l, r]`. For each query, the trade must lie inside `s[l..r]`. The query acts as if an outside `1` stood just before `s[l]` and just after `s[r]`, so a block of zeros touching an end of the query has a `1` beside it on that side. Those outside `1`s never change and are not counted.

For each query, return the number of `1`s in the whole string `s` after the best trade inside that query, or the current number if no trade helps. Return the answers in query order.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `s`
- `s` contains only `0` and `1`
- `1 <= queries.length <= 10^5`
- `queries[i] = [l, r]` with `0 <= l <= r < n`
