You are given two lists `a` and `b` of the same length, and a whole number `k`. Pick any set of indices, possibly none. The chosen A values `a[i]` are combined with bitwise OR, and the set is allowed only if that OR is at most `k`. The score of a set is the sum of `b[i]` over its indices.

Return the largest score an allowed set can reach. Picking no indices is allowed, so the answer is at least 0.

## Constraints

- `1 <= a.length == b.length <= 200000`
- `0 <= a[i] <= 1023`
- `0 <= b[i] <= 10^9`
- `0 <= k <= 1023`
