A permutation of length `n` holds every integer from 1 to `n` exactly once. You are given two permutations `a` and `b`, both of length `n`.

For each index `i` of `a`, find the position `j` in `b` where `b[j]` equals `a[i]`. Positions are 1-based, so the first element of `b` is at position 1.

Return the list of these positions, one for each index of `a`, in the same order as `a`.

## Constraints

- `1 <= n <= 100000`
- `a` and `b` are permutations of the integers from 1 to `n`
