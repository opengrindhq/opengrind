A bus route is a loop of `n` stops, numbered from `0` to `n - 1`. Each road joins a stop to the next one. `distance[i]` is the length of the road from stop `i` to stop `i + 1`, and the road from the last stop runs back round to stop `0`.

The bus can drive round the loop in either direction. Given a `start` stop and a `destination` stop, return the length of the shorter of the two routes between them.

## Constraints

- `1 <= n <= 10^4`, where `n` is the number of roads in `distance`
- `0 <= start, destination < n`
- `0 <= distance[i] <= 10^4`
