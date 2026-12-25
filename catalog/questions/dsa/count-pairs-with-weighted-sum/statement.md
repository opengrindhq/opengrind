You are given a list `values` of integers, and three integers `x`, `y` and `total`.

Count the pairs of positions `i` and `j` with `i` less than `j` where `values[i] * x + values[j] * y` equals `total`. So `x` always goes with the earlier position and `y` with the later one.

Positions start at 0. Two pairs are different when their positions differ, even if their values are equal. Return the number of pairs, or 0 when there are none.

<figure data-figure="question"></figure>

## Constraints

- `1 <= values.length <= 10^5`
- `-10^4 <= values[i] <= 10^4`
- `-100 <= x <= 100` and `-100 <= y <= 100`
- `-2 * 10^6 <= total <= 2 * 10^6`
- The answer can be larger than a 32-bit integer.
