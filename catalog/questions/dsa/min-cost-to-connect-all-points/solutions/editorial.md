## Grow one group, cheapest link first

Every point must be reachable, but nothing says which joins to pay for. With 5 points there are 10 possible joins, and we need only 4 of them.

It is tempting to join each point to the next one in the list. The picture below tries that on the fourth example.

<figure data-figure="list-order"></figure>

It connects everything, for 20. The best total is 16. We need a rule for picking joins that looks at distance, not at the list.

### Think of one group

Start with a single point and call it the group. Everything else is outside. Some join must leave the group, or the outside points are never reached.

The slow way is to measure every pair with one point inside and one outside, and take the shortest. Then do it all again for the next point. That is O(n²) pairs in each of n rounds, so O(n³) time. With 1,000 points it is about 170 million distances.

It does pick the right joins, though. The cheapest join out of the group is always safe. The picture below shows why, starting from a plan that skips it.

<figure data-figure="swap"></figure>

The plan must leave the group somewhere, and no way out costs less than the cheapest one. So swapping it in never raises the total. This is true for every group, so we can use the rule again and again.

### Remember the cheapest link

We don't need to measure every pair each round. For each outside point, keep one number: its cheapest link to the group. When a point joins, only links to that new point are new. So compare each entry with the distance to the new point, and keep the smaller.

The picture below runs this. Watch the grey arrows: each one is an outside point's best link, and it moves only when the new point is nearer.

<figure data-figure="grow"></figure>

Notice `[1, 1]`. Two later points join, and neither is nearer than `[3, 4]`. Its old link waits in the table until it is the cheapest one left.

This method is called Prim's algorithm. The set of joins it builds is a minimum spanning tree: it reaches every point, has no loop, and has the smallest total. The code's `link` list only records where each arrow ends. The answer needs just the distances.

### Two rules that fail

- **Join each point to the one before it in the list.** On `[[0, 0], [20, 0], [10, 0]]` it pays 20 + 10 = 30, but the answer is 20.
- **Join every point to the first one.** On `[[0, 0], [10, 0], [20, 0]]` it pays 10 + 20 = 30, but the answer is 20. The last point should join the middle one.

### Cost

There are n rounds, one for each point. Each round makes one pass over the points, to update the entries and find the smallest. That is O(n²) time, about a million steps for 1,000 points. The table holds one entry per point, so it is O(n) space.
