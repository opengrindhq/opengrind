## Measure every pick of three

Trying every triangle is easy to say. The hard part is measuring one. Most triangles here are slanted, so there is no flat base and no height to read off.

What we do have is steps. From one corner, each of the other two is some distance across and some distance up. The picture below cuts the triangle of the last example out of its box.

<figure data-figure="box"></figure>

Those steps are all we need. Call them `(dx1, dy1)` and `(dx2, dy2)`. Take the three pieces from the box and simplify, and the area is half of `dx1 × dy2 − dx2 × dy1`. That sum is called the cross product. The three pieces look different for other triangles, but the sum is the same. Only its sign can change, so we take the absolute value.

It uses no square roots. The coordinates are integers, so the sum is exact, and only the last halving can leave a `.5`.

Now let three loops pick the corners, each from all the points, and skip a pick that repeats a point. The picture below runs this on the same three points. Watch the last two columns.

<figure data-figure="every-order"></figure>

The answer is right, because every triangle gets measured. But three corners can be put in six orders, so each triangle is measured six times. At 50 points that is 117,600 measurements. The time is O(n³), and the space is O(1).

## Measure each set once

The order of the corners never changes the area. So one order is enough, and we choose the one where the positions go up: `i < j < k`. In code, `j` starts at `i + 1` and `k` starts at `j + 1`.

The picture below runs this on four points. Point 3 lies inside the triangle of the other three.

<figure data-figure="each-once"></figure>

Four points give 24 ordered picks, and here there are only four measurements.

### Why nothing is missed

Take the three corners of the largest triangle and put their positions in increasing order. The loops reach exactly that `i`, `j` and `k` once. So the largest area is measured, and nothing larger exists.

### Two traps

Now that each triangle comes up once, the sign matters. In the run above, the triangle with area 6 has the sum -12. Without the absolute value, the best would be 2, from the only positive sum. The test `signed-area-trap` catches this.

The second trap is integer division. An odd sum has a half in its area. The second example has the answer 14.5, and dividing integers would give 14.

If all the points are on one line, every sum is 0. The best starts at 0, so the answer is 0.

### Cost

There are `n(n − 1)(n − 2) / 6` sets of three. For 50 points that is 19,600, each with a few multiplications. The time is O(n³), a sixth of the work before. We store only the best area, so the space is O(1).

With far more points this would be too slow. At 50 there is no reason to do anything cleverer.
