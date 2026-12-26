A bus route is a loop of `n` stops, numbered from `0` to `n - 1`. `distance[i]` is the length of the road from stop `i` to stop `i + 1`. The last road, `distance[n - 1]`, runs from stop `n - 1` back to stop `0`.

<figure data-figure="question"></figure>

The bus can drive round the loop in either direction. Given a `start` stop and a `destination` stop, return the length of the shorter way between them. If they are the same stop, return `0`.

## Constraints

- `1 <= n <= 10^4`, where `n` is the number of roads in `distance`
- `0 <= start, destination < n`
- `0 <= distance[i] <= 10^4`
