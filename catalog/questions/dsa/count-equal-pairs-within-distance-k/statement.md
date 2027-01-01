You are given an array of integers `code` and an integer `k`.

Count the pairs of positions `i < j` where `code[i]` equals `code[j]` and `j - i` is at most `k`. One position can be part of several pairs.

<figure data-figure="question"></figure>

Return the number of pairs, or `0` when there are none. The answer can be larger than a 32-bit integer holds.

## Constraints

- `1 <= code.length <= 100000`
- `-10^9 <= code[i] <= 10^9`
- `0 <= k <= 100000`
