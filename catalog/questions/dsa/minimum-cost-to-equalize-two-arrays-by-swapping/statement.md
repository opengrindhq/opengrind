You have two arrays, `a` and `b`, of the same length. A swap takes one index `i` in `a` and one index `j` in `b` and exchanges `a[i]` with `b[j]`. Each swap costs the sum of the two values it exchanges, `a[i] + b[j]`, measured before the swap.

Return the smallest total cost of swaps that leaves both arrays holding the same values with the same counts, in any order. Return -1 if no set of swaps can do that.

## Constraints

- `1 <= a.length == b.length <= 10^5`
- `0 <= a[i], b[i] <= 10^9`
