You are given two arrays `a1` and `a2`, each of length `n`. Every value in both arrays is 0 or 1. Positions are counted from 0.

A span is a run of consecutive positions from `i` to `j`, where `i <= j`. A span is balanced when the sum of `a1` over the span equals the sum of `a2` over the same span.

Return the length of the longest balanced span, or 0 if no span is balanced.

## Constraints

- `1 <= n <= 100000`
- every value in `a1` and `a2` is 0 or 1
- `a1` and `a2` have the same length
