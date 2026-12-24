You are given two lists of distinct integers, `pushed` and `popped`. They hold the same values, perhaps in a different order.

You start with an empty stack and place the values of `pushed` on it one at a time, in the order given. At any moment, you may remove the value on top. Every value is removed exactly once.

Return `true` if the values can be removed in exactly the order of `popped`, and `false` if they can't.

<figure data-figure="question"></figure>

## Constraints

- `1 <= pushed.length <= 1000`
- `0 <= pushed[i] <= 1000`
- Every value in `pushed` is unique.
- `popped` has the same length as `pushed` and holds the same values in some order.
