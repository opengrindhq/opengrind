## Join linked circles, then check the two edge groups

A route can bend anywhere, so there are endless routes to try. We can't search them all. So ask the opposite: what would stop every route?

Paint the left and top edges blue, and the bottom and right edges orange. Both corners of the route are places where blue meets orange. So a route always has blue on one hand and orange on the other. To block every route, a wall of circles must reach from blue to orange.

One circle can be that wall, if it reaches both colours. Checking circles one at a time is quick, but it is not enough. The picture below tries it on two circles.

<figure data-figure="one-by-one"></figure>

So the question becomes: does a chain of circles, each meeting the next inside the rectangle, run from blue to orange? That needs two tests.

### Does a circle reach an edge?

Find the point of the edge nearest to the centre. If the centre is past the end of the edge, that point is a corner. The circle reaches the edge when this distance is at most the radius. The picture below measures the fourth example.

<figure data-figure="sides"></figure>

Measuring to the endless line through the edge is a common slip. Circle 2 is close to the line of the right edge, but only far above the rectangle. With that slip, `example-4` returns `false`.

### Do two circles meet inside the rectangle?

Two circles overlap when their centres are no farther apart than the sum of the radii. But the route never leaves the rectangle, so an overlap outside it blocks nothing.

One point settles it. Split the line between the centres in the ratio of the radii. If the circles overlap, that point is inside both.

<figure data-figure="meeting-point"></figure>

For circles `i` and `j` the point is `(xi * rj + xj * ri) / (ri + rj)` across, and the same with `y` up. Centres have positive coordinates, so only the right and top edges need a check. Multiply by `ri + rj` instead of dividing, and every number stays an integer.

### Put the circles into groups

Now keep groups. Blue and orange start as two groups of their own. A circle that reaches a colour joins that group. Two circles that meet inside join their groups. Union-find does this: each member points to a parent, and following parents leads to the root that names the group.

The picture below tests every pair in the fourth example. Watch the last pair.

<figure data-figure="pairs"></figure>

At the end, compare the roots of blue and orange. The same root means a chain runs across, so the answer is `false`. Different roots mean `true`.

### Why it is correct

If blue and orange share a group, a solid chain of circles crosses the rectangle, and every route must hit it. If they don't, the circles on the blue side never meet the rest inside the rectangle. A route can follow the outline of the blue side, just off it, all the way to the far corner.

Skipping the inside test breaks this. On `trap-overlap-outside`, two circles overlap only beyond the far corner. Joining them returns `false`, though the straight diagonal is clear.

### Cost

With `m` circles there are about `m² / 2` pairs, and each takes a few multiplications. That is O(m²) time, or half a million pairs for 1,000 circles. The parents take O(m) space. Products reach about 4 × 10^18, so C++ and Java need 64-bit integers, and JavaScript needs `BigInt`.
