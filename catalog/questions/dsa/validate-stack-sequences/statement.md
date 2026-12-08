You are given two lists of distinct integers, `pushed` and `popped`. Picture an empty stack. The values of `pushed` are placed on the stack one at a time, in the order given. At any moment, the value on the top may be removed. Every value is removed exactly once, and the stack may be empty or not between steps.

Return `true` if `popped` could be the removal order from some such sequence of placements and removals, and `false` otherwise.

## Constraints

- `1 <= pushed.length <= 1000`
- `0 <= pushed[i] <= 1000`
- Every value in `pushed` is unique.
- `popped` has the same length as `pushed` and holds the same values in some order.
