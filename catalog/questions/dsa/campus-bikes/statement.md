A campus is drawn on a grid. There are `n` workers and `m` bikes, and every worker needs its own bike. Positions are given as whole-number points, and every worker and bike sits at a different point.

Assign bikes one at a time. At each step, look at all workers and bikes that are still free. Pick the worker and bike pair with the smallest Manhattan distance between them. When two or more pairs tie on that distance, the one with the lower worker index wins. If they still tie, the lower bike index wins. Give that bike to that worker, and repeat until every worker has a bike.

The Manhattan distance between points `(x1, y1)` and `(x2, y2)` is `|x1 - x2| + |y1 - y2|`.

Return a list `answer` with one entry per worker. Entry `i` holds the index of the bike given to worker `i`.

## Constraints

- `1 <= n <= m <= 1000`
- `workers[i]` and `bikes[j]` each hold two values, `x` then `y`
- `0 <= x, y < 1000` for every worker and bike
- Every worker and bike position is different from all the others
