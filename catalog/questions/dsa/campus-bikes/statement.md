A campus has `n` workers and `m` bikes, each at its own point `[x, y]`. Every worker needs a bike of their own.

Bikes are handed out one at a time. Each time, look at every worker without a bike and every bike not yet taken. Match the worker and bike that are closest to each other. Repeat until every worker has a bike.

If several pairs are equally close, choose the one with the lower worker index. If there is still a tie, choose the one with the lower bike index.

Distance is the Manhattan distance: between `[x1, y1]` and `[x2, y2]` it is `|x1 - x2| + |y1 - y2|`.

Return a list `answer`, where `answer[i]` is the index of the bike given to worker `i`. Indices start at 0.

The picture shows the fourth example. `W0` is worker 0 and `B0` is bike 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= m <= 1000`
- `workers[i]` and `bikes[j]` are `[x, y]`, two integers
- `0 <= x, y < 1000`
- No two points are the same, whether worker or bike
