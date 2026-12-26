You are given a list `arr` of nonzero integers. Count the pairs of positions `i` and `j`, with `i` different from `j`, where `arr[i]` is the negative of `arr[j]`.

<figure data-figure="question"></figure>

Each pair is counted once, so positions 0 and 1 make the same pair as positions 1 and 0. Values can repeat. The same values at other positions make another pair, and one position can be in several pairs.

Return the number of pairs, or 0 if there are none. The answer can be too large for a 32-bit integer.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^9 <= arr[i] <= 10^9`
- `arr[i] != 0`
