You are given a list `a` of exactly four integers and a list `b` with at least four integers. Pick four spots in `b`, moving strictly rightward: the first spot is paired with `a[0]`, the second with `a[1]`, and so on. Each `a[k]` is multiplied by the value at its spot, and the four products are added together.

Return the largest total that can be reached.

## Constraints

- `a.length == 4`
- `4 <= b.length <= 10^5`
- `-10^5 <= a[i], b[i] <= 10^5`
