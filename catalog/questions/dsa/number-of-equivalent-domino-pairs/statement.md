Each domino is a pair of numbers from 1 to 9, written as `[a, b]`. A domino can be turned around, so `[a, b]` and `[b, a]` are the same domino seen from the other end. Two dominoes are equivalent when one of them can be turned to match the other.

Count the pairs of positions `(i, j)` with `i < j` where the dominoes at `i` and `j` are equivalent. Return that count.

## Constraints

- `1 <= dominoes.length <= 4 * 10^4`
- `dominoes[i].length == 2`
- `1 <= dominoes[i][j] <= 9`
