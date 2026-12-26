Consider a binary string `s` with `n` characters. A `1` is an active section, and a `0` is an inactive one. A block is a run of equal characters that can't be made longer.

You are given queries `[l, r]`, both ends included. Each query allows at most one trade inside `s[l..r]`. A trade has two steps:

1. Pick a block of `1`s that has a `0` on each side, and turn every `1` in it into `0`.
2. Then pick a block of `0`s that has a `1` on each side, and turn every `0` in it into `1`.

Only the characters inside the query count for these blocks, with one addition. The query acts as if an outside `1` stood just before `s[l]` and just after `s[r]`. So a block of `0`s that touches an end of the query has a `1` on that side. A block of `1`s that touches an end has no `0` there. The outside `1`s never change and are not counted.

For each query, return the number of `1`s in the whole string `s` after the best trade, or the current number if no trade helps. Every query starts again from the original `s`. Return the answers in query order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `s`
- `s` contains only `0` and `1`
- `1 <= queries.length <= 10^5`
- `queries[i] = [l, r]` with `0 <= l <= r < n`
