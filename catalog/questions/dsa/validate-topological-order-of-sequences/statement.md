You are given a number of items `n`, numbered from 0 to `n - 1`, and a list of dependencies. A dependency `[a, b]` means item `a` must come before item `b`. The same dependency may appear more than once, and `a` may equal `b`; no sequence can satisfy a dependency where `a` equals `b`.

You are also given several sequences of items. For each sequence, decide whether it is a valid order for these dependencies. A sequence is valid when it has exactly `n` entries, lists every item once, and for every dependency `[a, b]`, item `a` appears before item `b`.

Return a list of booleans with one answer per sequence, in the same order: `true` if the sequence is valid, otherwise `false`.

## Constraints

- `1 <= n <= 100000`
- `0 <= len(edges) <= 100000`, and every number in a dependency is between 0 and `n - 1`
- `1 <= len(orders) <= 10`
- Every number in every sequence is between 0 and `n - 1`, and each sequence has at most 100000 entries
- The total length of all sequences is at most `10^6`
