Think of a list `a` with `n` entries, plus three fixed numbers `b`, `k` and `m`. From these, build a second list with one entry for each entry of `a`. Begin with a carry of 0. The new entry at each place is the carry times the matching entry of `a`, plus `b`, and then its leftover after division by `m`. That leftover becomes the carry for the following place.

Report, in order, every produced entry that does not exceed `k`. An entry that occurs several times is reported each time it occurs. If no entry qualifies, report an empty list.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `a`
- `0 <= a[i] <= 10^4`
- `0 <= b <= 10^6`
- `1 <= m <= 10^6`
- `0 <= k <= 10^6`
