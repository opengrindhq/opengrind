## Test each point against the first two

It's easy to see whether points on a drawing are in line. The hard part is saying it exactly, with numbers, for a line in any direction.

### The slow way

Points are on one line when every three of them are. So we could test every group of three. For 1,000 points that is about 166 million groups, or O(n³) time.

Most of that work repeats itself. Two different points already fix a line: exactly one line goes through both. So take the first two points. If one line holds everything, it can only be that one. Now each later point needs a single test: is it on the line through the first two?

### The test

The first step goes from the first point to the second: `dx` across and `dy` up. A later point has its own step from the first point: `across` and `up`.

The two steps usually go different distances, so we can't compare them directly. But we can repeat them. Take the later point's step `dx` times, and the first step `across` times. Both walks have now gone `dx × across` across.

- The later point's walk ends at `height = dx × up`.
- The first step's walk ends at `needed = dy × across`.

The picture below does this for the second example. Watch where the two walks end.

<figure data-figure="same-reach"></figure>

So the test is `height == needed`. Comparing these two products is called the cross product test.

A count can be negative, when a point is to the left of the first one. Then the walk goes backwards along the same line, and the test still holds. That is why the points can come in any order.

Now test every later point, and stop at the first one that fails. The next picture has five points.

<figure data-figure="every-point"></figure>

### Why it's correct

If `dx` isn't 0, both walks end equally far across. Equal heights then mean the same spot, so both steps follow one line. Different heights mean two lines.

If `dx` is 0, the line is vertical. Then `height` is always 0. The first two points differ, so `dy` isn't 0, and `needed` is 0 only when `across` is 0. Those are exactly the points straight above or below.

<figure data-figure="vertical"></figure>

With only two points, the loop has nothing to test, and the answer is `true`.

Three near-misses break this:

- **Stopping after the third point.** In `bent-at-end`, the first three points are in line, and the last one is not.
- **Starting the loop one point late.** In `skipped-third`, only the third point is off the line.
- **Dividing `dy` by `dx`.** That number is the slope, and a vertical line has none. In `vertical-line` it would divide by zero.

### Cost

Each later point takes two multiplications and one comparison, so the time is O(n). We keep the first point and one step, so the space is O(1). At least one look at every point is needed, since any point could be the one off the line.
