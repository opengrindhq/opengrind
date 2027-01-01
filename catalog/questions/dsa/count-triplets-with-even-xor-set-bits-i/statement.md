You are given three arrays of integers, `a`, `b` and `c`. A triplet picks one index from each array, giving the values `a[i]`, `b[j]` and `c[k]`.

Return how many triplets have a combined value `a[i] XOR b[j] XOR c[k]` with an even number of 1s in binary. Zero 1s is an even number, so a combined value of 0 counts.

<figure data-figure="question"></figure>

Triplets are told apart by their indices. Two triplets with the same values at different indices count as two.

## Constraints

- `1 <= a.length, b.length, c.length <= 2000`
- `0 <= a[i], b[j], c[k] <= 10^9`
