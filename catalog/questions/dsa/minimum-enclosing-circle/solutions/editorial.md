## Shuffle and grow the circle

Checking a circle is easy: measure from its centre to every point. The hard part is that the centre can be anywhere on the plane.

The average of the points looks like a natural centre. The picture below tries it on the six points of the fourth example.

<figure data-figure="average-centre"></figure>

A crowd of points inside should make no difference: only the points on the edge matter. Two points fix the smallest circle when they sit at opposite ends of it. Otherwise it takes three.

So one correct way is to try every pair and every three points, and keep the smallest circle that holds everything. There are about n³ groups of three, and each check reads n points. That is O(n⁴) time, far too slow for 100,000 points.

### A point left outside goes on the edge

Take the points one at a time, and keep the smallest circle for those seen so far. If the next point is inside, the circle is still right. If it is outside, we need a new circle, but we know something about it: **the new point is on its edge**.

The picture below shows why. Watch what happens to a circle that holds D with room to spare.

<figure data-figure="must-touch"></figure>

The green circle can't be wider than the red one, because it is on the way from red to the smaller blue one. If red holds all of blue, they don't cross, but it can shrink towards blue in the same way.

### Rebuild around that point

Now D is fixed on the edge. Go through the earlier points again, and use the same rule. A point left outside must be on the edge too. With two points fixed, a third left outside completes the circle.

The picture below shuffles the same six points and follows every check of the run. Watch the grid: each red row is a point outside, and the next row has a new circle.

<figure data-figure="rebuild"></figure>

These are the three nested loops in the code. `i` finds a point outside, `j` finds a second for the edge, and `k` finds the third. Each inner loop reads only the points before the one just fixed, because the later ones get their own turn.

For two points, the centre is their midpoint. For three, it is the place equally far from all of them, which comes from two linear equations. The value `d` is zero when the three are on one line, so the code skips that case.

### Shuffle first

Three nested loops look like O(n³). The picture below shows the same run by its outer loop, with the work that never happens.

<figure data-figure="skipped"></figure>

A bad order can still ruin this. In the test `line-cloud` the points run from left to right, five at each place, so each new place is outside. That order costs about a billion checks.

So shuffle the points before starting. Then each point is equally likely to come last.

Think about the last of the six. If it is C, E or F, the other five already had the final circle, because A, B and D were among them. That costs one check. Only if A, B or D comes last is there a rebuild, over the five others.

With n points, at most three of them force a rebuild by coming last. So the chance is at most 3 in n, and the rebuild goes through fewer than n points. That is under 3 points on average, however many there are.

The same argument covers the inner loops. With one point fixed, at most two others decide the circle, so the innermost loop is rare too. This is **Welzl's algorithm**, written as a randomized incremental loop.

### A near miss

It is tempting to keep the old circle and stretch it until it reaches the new point. But that circle also holds the empty parts of the old one. On the square in the second example, taken in the order given, it ends up too large.

### Cost

In a fresh random order, each point costs at most about ten distance checks on average. That is O(n) expected time for every input. An unlucky order can cost more, but nobody can choose an input that forces one.

A fixed seed gives that up. The Python, C++ and Java code here shuffles the same way each time, so someone who knows the seed could build a slow input. Use a fresh seed where that matters. The shuffled copy of the points takes O(n) space.

Compare distances with a small allowance, `1e-7` here. Rounding can put a point that is on the edge a hair outside it, which would start a rebuild for nothing.
