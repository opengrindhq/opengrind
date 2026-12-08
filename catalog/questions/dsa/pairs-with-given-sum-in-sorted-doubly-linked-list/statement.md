A sorted doubly linked list holds distinct positive integers in increasing order from head to tail. You are given its values in that order as `values`, and a target sum `k`.

Return every pair of different nodes whose values add up to `k`. Each pair is written `[a, b]`, where `a` is the smaller value. List the pairs ordered by `a`, smallest first. If no pair works, return an empty list.

## Constraints

- `0 <= values.length <= 10^5`
- `1 <= values[i] <= 10^6`
- `values` is strictly increasing
- `1 <= k <= 2 * 10^6`
