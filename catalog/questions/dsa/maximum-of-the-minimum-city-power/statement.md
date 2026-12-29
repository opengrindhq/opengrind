A row of `n` cities is numbered from `0` to `n - 1`. City `i` starts with `stations[i]` power stations.

A station in city `i` powers every city `j` with `|i - j| <= r`, its own city included. The power of a city is the number of stations that power it, counted across the whole row.

<figure data-figure="question"></figure>

You may build `k` more stations. Each one can go in any city, and it has the same range `r` as the existing stations. You must build all `k`, in one city or spread across several.

Return the largest value that the weakest city's power can reach if the new stations are placed well.

## Constraints

- `1 <= n <= 10^5`
- `0 <= stations[i] <= 10^5`
- `0 <= r <= n - 1`
- `0 <= k <= 10^9`
