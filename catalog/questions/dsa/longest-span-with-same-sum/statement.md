You are given two arrays `a1` and `a2` of the same length `n`. Every value in both arrays is 0 or 1. Positions are counted from 0.

A span is a run of consecutive positions from `i` to `j`, where `i <= j`. A span is balanced when the values of `a1` at those positions add up to the same sum as the values of `a2` at the same positions.

<figure data-figure="question"></figure>

Return the length of the longest balanced span, or 0 if no span is balanced.

## Constraints

- `1 <= n <= 100000`
- every value in `a1` and `a2` is 0 or 1
