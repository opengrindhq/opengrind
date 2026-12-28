There are `n` items, numbered from `0` to `n - 1`, and a list of dependencies, `edges`. A dependency `[a, b]` means item `a` must come before item `b`.

You are also given `orders`, a list of sequences of items. A sequence is valid when both of these hold:

- It lists every item exactly once, so it has exactly `n` entries.
- For every dependency `[a, b]`, item `a` appears somewhere before item `b`. They need not be next to each other.

Return a list of booleans, one for each sequence in the same order: `true` if the sequence is valid, otherwise `false`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= 10^5`, and each dependency is `[a, b]` with `0 <= a, b < n`.
- The same dependency may appear more than once.
- `a` and `b` may be equal. An item can't come before itself, so then no sequence is valid.
- `1 <= orders.length <= 10`
- Each sequence has from `0` to `10^5` entries, and every entry is between `0` and `n - 1`.
- All the sequences together have at most `10^6` entries.
