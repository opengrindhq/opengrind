Build a list that holds each whole number from 1 to `n` exactly once, in some order.

A list like that is good when no value sits exactly halfway between two other values, one to its left and the other to its right. In other words, for any three positions `i < k < j`, the value at `k`, doubled, must not equal the value at `i` plus the value at `j`.

Return any good list of length `n`. A good list exists for every `n` within the limits.

## Constraints

- `1 <= n <= 1000`
