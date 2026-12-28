## Check every line for every rectangle

With heights and overlaps in the picture, there seems to be a lot to compare. But a line runs forever up and down, so the heights never decide anything. If its x-position is strictly between a rectangle's two sides, it must cross the bottom and the top. That is always two points.

So the simplest way is to check every line against every rectangle, and add 2 when `x1 < x < x2`. The picture below does this on the first example. Each cell of the grid is one check.

<figure data-figure="every-line"></figure>

This is correct, because no pair is skipped. But every pair costs a check, so the time is O(n·m), with O(1) space. With 100,000 lines and 100,000 rectangles, that is 10 billion checks, which is far too slow.

## Sort the lines and count with binary searches

The slow version looks at each line to learn whether it is inside. We don't need to know which lines are inside, only how many.

Put the lines in order once. Now the lines inside a rectangle stand side by side, with none missing between them. So two counts are enough:

- how many lines are before the right side
- how many lines are on or left of the left side

The first count holds every line inside, plus some lines too far left. The second count is exactly those extra lines. Subtract it, and the lines inside are left.

The picture below settles three rectangles. Watch the first one, where lines lie on both sides.

<figure data-figure="side-counts"></figure>

### Finding each count

We still need each count without walking along the whole list. Look at the middle line. If it is on or left of the side, so is every line before it. If it is right of the side, so is every line after it. Either way, one look settles half of the lines that are left. This is binary search.

The picture below finds the left count for each of the same three rectangles.

<figure data-figure="halving"></figure>

The count before the right side works the same way, with `<` in place of `<=`. Libraries call the two searches upper bound (`<=`) and lower bound (`<`).

### Why the two searches differ

A line on a side gives no points, so it must stay out of the answer at both ends.

- **On the left side,** it must be taken away. So the left count includes it, with `<=`.
- **On the right side,** it must never be counted. So the right count leaves it out, with `<`.

Using `<` for both is the common mistake. On the test `edge-only`, the lines are 2, 2 and 8, and the rectangle runs from 2 to 8. Every line is on a side, so the answer is 0. With `<` for both, the two lines at 2 are never taken away, and the result is 4.

The total needs care too. All 100,000 lines can be inside all 100,000 rectangles, which makes 20 billion points. Keep the total in a 64-bit integer.

### Cost

Sorting takes O(n log n) time. Each rectangle then needs two searches of O(log n), at most 17 looks each for 100,000 lines. The total is O((n + m) log n) time. The sorted copy takes O(n) space.
