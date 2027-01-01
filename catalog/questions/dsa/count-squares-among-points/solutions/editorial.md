## Test every group of four

A square can sit at any angle. So we can't just look for points that share a row or a column.

The simplest way is to take every group of four points and ask whether it is a square. The six distances between four points settle that. A square has four equal sides and two equal diagonals, and a diagonal squared is twice a side squared. No other four points fit that pattern.

Compare squared distances. They are integers, so nothing is rounded.

The picture below tests every group in the fourth example. Watch the row of six distances that each group adds.

<figure data-figure="every-four"></figure>

Each group is tested once, so each square is counted once. But 500 points make about 2.6 billion groups. That is O(n⁴) time and O(1) space, which is too slow. Most groups fail, and we learn nothing from them.

## Turn each pair into a side

Two points are enough to say where the rest of the square must be.

Suppose two points are one side. The next side has the same length and meets it at a right angle. So on each side of that line, only one place is left for each missing corner. The picture below shows one side, then the two corners it asks for.

<figure data-figure="one-side"></figure>

In numbers, a step of `(dx, dy)` turned a quarter turn to the left becomes `(-dy, dx)`. Add the turned step to both ends, and you have the two missing corners. Now there is nothing to search for. We only ask whether those two places hold points. A hash set, a collection that finds an item in about constant time, answers that.

So put every point in a hash set. Then take every ordered pair of points as a walk along a side, and look up its two corners.

The picture below runs this on the second example. Each cell of the grid is one walk. Watch which walks find a square, and how many do.

<figure data-figure="walks"></figure>

### Why dividing by four is right

Walk around a square with its inside on your left. You pass along each of its four sides once, and each of those walks finds it. Walk a side the other way and you turn away from the square. A diagonal is not a side, so it doesn't find this square either.

So every square is counted exactly four times, and the total divided by four is the answer. Without the division, the first example returns 4 when the answer is 1.

Both corners must be there. If you look up only one, three points can pass for a square. On `lattice-minus-centre`, a grid of nine points with the middle one missing, that returns 3 when the answer is 2.

A point must not be paired with itself either. Its step is `(0, 0)`, so both corners land on the point itself and it counts as a side. The first example then returns 2.

### Cost

There are `n × (n - 1)` ordered pairs, and each takes two lookups. That is O(n²) time on average, about 250,000 walks for 500 points. The hash set holds every point, so it takes O(n) space.
