The numbers `1` to `n` sit in a row, in order. You are given a list of conflicting pairs, each written `[a, b]`, in either order. A subarray, a run of neighbours in the row, is blocked when it holds both numbers of at least one pair on the list. The same pair can appear more than once, and each copy counts as its own pair.

<figure data-figure="question"></figure>

Remove exactly one pair from the list. Then count the non-empty subarrays that no pair still on the list blocks. Return the largest count you can reach by choosing which pair to remove.

## Constraints

- `2 <= n <= 10^5`
- `1 <= conflicting_pairs.length <= 2 * n`
- `conflicting_pairs[i] = [a, b]` with `1 <= a, b <= n` and `a != b`
