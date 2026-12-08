You are given `lengths`, where `lengths[i]` is the length of word `i`, and two integers `k` and `m`. The words must stay in the order given. Break them into contiguous groups, where each group becomes one printed row. No row may use more than `k` characters.

Inside a row, each pair of neighbouring words is joined by exactly one blank character. So a row holding words `i` through `j` uses the lengths of those words plus one blank for each gap between them.

The unused room at the end of a row is `k` minus the width it uses. If that unused room is no more than `m`, the row scores +1. Otherwise it scores -1.

Find the maximum total score you can reach when every word is placed in exactly one row.

## Constraints

- `1 <= lengths.length <= 10^5`
- `1 <= lengths[i] <= k`
- `1 <= k <= 10^4`
- `0 <= m <= k`
