There are `n` cities, numbered `0` to `n - 1`. `dist[a][b]` is the distance between cities `a` and `b`. It is the same in both directions, and each city is at distance `0` from itself.

Place servers in exactly `k` different cities. Each city uses its nearest server, so a city that has a server is at distance `0` from one.

<figure data-figure="question"></figure>

Look at the city that is farthest from its nearest server. Choose the `k` cities so that this distance is as small as possible, and return it.

Use only the distances in the table. Two different cities can be at distance `0`, and a direct distance can be longer than a way through a third city.

## Constraints

- `1 <= k <= n <= 12`
- `dist[i][j] == dist[j][i]` and `dist[i][i] == 0`
- `0 <= dist[i][j] <= 10^4`
