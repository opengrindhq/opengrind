## Pattern

Count arrangements by how many positions they leave unfixed, then add up a short range of cases.

## Key insight

With `k` at least `n - 4`, only at most four positions can fail to hold their own index. For each count `m` of unfixed positions, choose them in `C(n, m)` ways and count the arrangements of those positions where none sits on its own index. Those counts are `1`, `0`, `1`, `2`, `9` for `m` from 0 to 4, so the answer is a short sum.

## Questions that lead there

1. Listing every permutation is the obvious start. How many are there when `n` is near 10^15?
2. What does `k` at least `n - 4` say about how many positions can be unfixed?
3. If you first choose which positions are unfixed, what is left to count?
4. For `m` unfixed positions, how many arrangements leave none of them in place? Try `m` = 2 by hand.
5. Which values of `m` can actually occur for a given `n` and `k`?
6. Why do the divisions by factorials need modular inverses here?

## Traps

- **Reading at least as exactly.** Ask whether the identity counts when there are six positions and k is four. Let them run `exact-only-trap`.
- **Dropping the boundary.** Ask whether a permutation with exactly k fixed points should count, especially when every position is fixed. Let them run `four-four`.
- **Stopping the sum early.** Ask how many positions can be unfixed when k is n minus 4. Let them run `ten-six`.

## Prerequisites

- Binomial coefficients and how to count choices.
- Modular arithmetic, including modular inverses computed with a power.
- Permutations with no fixed points, at least for small sizes.
