## Shuffle and grow the circle

Checking a circle is easy: measure the distance from its centre to every point. The hard part is that the centre can be anywhere on the plane, not just at a point.

The average of the points looks like a natural centre. The picture below tries it on three points.

<figure data-figure="average-centre"></figure>

Only the points on the edge matter. Two points fix the smallest circle when they sit at opposite ends of it. Otherwise it takes three.

So one correct way is to try every pair and every three points, and keep the smallest circle that holds everything. There are about n³ groups of three, and each check reads n points. That is O(n⁴) time, far too slow for 100,000 points.

### A point left outside goes on the edge

Take the points one at a time, and keep the smallest circle for those seen so far. If the next point is inside, the circle is still right. If it is outside, we need a new circle, but we know something about it: **the new point is on its edge**.

The picture below shows why. Watch what happens to a circle that holds D with room to spare.

<figure data-figure="must-touch"></figure>

The green circle can't be wider than the red one, because it is on the way from red to the smaller blue one. If red holds all of blue, they don't cross, but it can shrink towards blue in the same way.

### Rebuild around that point

Now D is fixed on the edge. Go through the earlier points again, and use the same rule. A point left outside must be on the edge too. With two points fixed, a third left outside completes the circle.

The picture below follows the rebuild for D, one circle at a time.

<figure data-figure="rebuild"></figure>

These are the three nested loops in the code. `i` finds a point outside, `j` finds a second for the edge, and `k` finds the third. Each inner loop reads only the points before the one just fixed, because the later ones get their own turn.

For two points, the centre is their midpoint. For three, it is the place equally far from all of them, which comes from two linear equations. The value `d` is zero when the three are on one line, so the code skips that case.

### Shuffle first

Three nested loops look like O(n³). The picture below runs the outer loop on the same six points, and shows the work that never happens.

<figure data-figure="skipped"></figure>

A bad order can still ruin this. In the test `line-cloud` the points run from left to right, five at each place, so each new place is outside. Taking the 100,000 points in that order costs about a billion checks.

So shuffle the points before starting. The last picture shows why a rebuild is then rare.

<figure data-figure="last-one"></figure>

The same argument covers the inner loops. With one point fixed, at most two others decide the circle, so the innermost loop is rare too. This is **Welzl's algorithm**, written as a randomized incremental loop.

### A near miss

It is tempting to keep the old circle and stretch it until it reaches the new point. That circle holds everything, but it also holds all of the old circle, even the empty parts. On the square in the second example it ends up too large.

### Cost

Each point costs at most about ten distance checks on average, whatever the input. That is O(n) expected time. An unlucky shuffle can cost more, but no input can force one. The shuffled copy of the points takes O(n) space.

Compare distances with a small allowance, `1e-7` here. Rounding can put a point that is on the edge a hair outside it, which would start a rebuild for nothing.
