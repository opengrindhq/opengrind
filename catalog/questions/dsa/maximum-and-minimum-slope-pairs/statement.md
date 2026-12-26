You are given `n` points in order. Point `i` is `points[i] = [x, y]`. A point may lie to the left or to the right of the one before it.

For each pair of neighbours, point `i` and point `i + 1`, the slope is the rise over the run: `(y of point i+1 - y of point i)` divided by `(x of point i+1 - x of point i)`. Pair `i` is the pair made of points `i` and `i + 1`, so there are `n - 1` pairs, numbered from 0. A line that goes down from left to right has a slope below zero.

<figure data-figure="question"></figure>

Find the pair with the largest slope and the pair with the smallest slope. If several pairs share the largest or smallest slope, take the one with the lowest number.

Return a list of two numbers: the number of the largest-slope pair, then the number of the smallest-slope pair.

## Constraints

- `2 <= n <= 1000`
- `-10^9 <= x <= 10^9` and `-10^9 <= y <= 10^9` for every point
- Neighbouring points never have the same `x`, so every slope is defined.
