Three integer arrays `a`, `b` and `c` are given. From each array, pick one index. The three picked values are combined with XOR. Count the picks whose combined value has an even number of 1s in its binary form.

Picks are counted by index, so two picks with the same values but different indices are different picks.

## Constraints

- `1 <= a.length, b.length, c.length <= 2000`
- `0 <= a[i], b[j], c[k] <= 10^9`
