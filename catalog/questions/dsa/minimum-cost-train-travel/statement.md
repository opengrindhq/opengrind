A train line has `N` stations, numbered from `0` to `N - 1`. A ticket takes you from station `i` to any later station `j`, and its fare is `price[i][j]`.

You start at station `0`. You may buy as many tickets as you like, one after another, each from the station where you are. Return the least total cost to reach station `N - 1`.

Entries with `j <= i` are filler, not tickets. They can hold any value, so ignore them. When `N` is 1, you are already at the last station, so the cost is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 400`, where `price` has `N` rows of `N` integers
- `0 <= price[i][j] <= 10000` for every entry, filler included
