You are given `values`, a list of positive integers, and a cost `limit`.

An operation picks any positive integer `x`. Every value above `x` is reduced to `x`. The cost of the operation is the total amount taken off: the sum of the values before the operation minus the sum after it. Each operation works on the values left by the one before it, and its cost must be at most `limit`.

Return the fewest operations needed so that all values end up equal. If they are already equal, return 0. A solution always exists.

## Constraints

- `1 <= values.length <= 10^5`
- `1 <= values[i] <= 10^4`
- `values.length <= limit <= 10^9`
