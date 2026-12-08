You have an even number `n`. Start with a list `perm` that holds `0` through `n - 1` in order, so `perm[i] = i` at the start.

One operation builds a new list from `perm` by dealing it out. The first half of `perm` goes, in order, onto the even positions 0, 2, 4, and so on. The second half goes, in order, onto the odd positions 1, 3, 5, and so on. The new list then replaces `perm`.

Return the fewest operations, and at least one, after which `perm` holds `0` through `n - 1` in order again.

## Constraints

- `2 <= n <= 1000`
- `n` is even
