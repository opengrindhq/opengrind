## Measure as far as any signal goes

The quality of one point is easy to work out. The hard part is which points to try, because the plane has no end.

Standing on a tower gives its full quality, so the towers' own points look like the place to search. But a point between several towers can collect a signal from each. The picture below tries only the towers of `triangle-spot`, and misses such a point.

<figure data-figure="only-towers"></figure>

So we need the points between the towers too. Luckily, signals stop. A tower reaches no farther than `radius`, so nothing gets past the largest tower `x` plus `radius`. The same holds for `y`. Beyond that, every point has quality 0.

That leaves a grid we can fill. For each point, go over the towers, add up the signals, and write down the total. Then read the grid in order of `x`, then `y`, and take the first largest total.

The picture below fills the grid for the third example. Watch the point (1, 1), which has no tower on it.

<figure data-figure="every-total"></figure>

### Cost

Towers stand at 50 at most, so with radius `r` each side of the grid has up to 51 + `r` points. With `n` towers that is O(n × (50 + r)²) time. The grid takes O((50 + r)²) space.

## Measure every point in the box

Many of those points are past the last tower. Can one of them ever be the answer?

Take a point below every tower row, and move it straight up to the last row that has a tower. The picture below shows what happens to the distances.

<figure data-figure="pull-back"></figure>

Every tower gets closer, so each signal stays the same or grows. The new point also has a smaller `x`, so it wins a tie. The same argument works for `y`. So no point past the last tower is ever needed.

The constraints keep every tower between 0 and 50. So the answer is always in the box from 0 to 50 on each side. That is 51 × 51 = 2,601 points, whatever the radius.

We don't need the grid either. Go through `x` from 0 up, and for each `x` go through `y` from 0 up. Keep only the best point so far. Trying every candidate like this is called brute force, and here the box is small enough for it.

### Why the order matters

The scan meets the smallest `x` first, and for each `x` the smallest `y`. So the first point to reach the highest total is the one to return. Move only when a total is strictly higher. The picture below scans `two-on-line` up to its last tower, but it uses `>=` instead and returns the wrong point.

<figure data-figure="moves-on-tie"></figure>

Round each signal down before adding it. On `round-each-signal`, the point (0, 1) gets 4.5 from each of two towers. That counts as 4 + 4 = 8, not 9.

To test the reach, compare squared distances: `dx² + dy² <= radius²`. That keeps the test in integers.

### Cost

Each of the 2,601 points looks at every tower, so the time is O(n × 2601). With 50 towers that is about 130,000 small steps. Only the best point and its total are stored, so the space is O(1).
