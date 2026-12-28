## Lower the unknown edges one at a time

One unknown weight can change which route is the shortest. So we can't pick a route, pad it to the target, and stop there. Another route may now be shorter.

Start with the two extremes. A heavier edge never makes a distance shorter.

- With every unknown edge at the largest weight, the distance is as long as it can be. If that is under the target, no answer exists.
- With every unknown edge at 1, the distance is as short as it can be. If that is over the target, no answer exists.

Otherwise the target lies between them. So walk from one extreme to the other. Start with every unknown edge at the largest weight, and turn them down to 1, one at a time. After each, measure the shortest distance again with Dijkstra's algorithm, which finds shortest distances when no weight is negative.

The picture below does this on the fourth example, with a letter on each unknown edge. Watch for the step where the distance passes the target.

<figure data-figure="lower-in-turn"></figure>

### Set the edge that made the difference

Turning E down took the distance from over the target to under it. Nothing else changed in that step. So E is the only edge we still have to set.

A route through E is E's weight plus a walk to one end and a walk from the other. Those two walks don't use E, so their lengths are fixed. We can measure them with E left out, once from the start and once from the end.

<figure data-figure="set-edge"></figure>

An edge can be crossed both ways, so work out both sums and keep the smaller. The input lists E as `[4, 1, -1]`, but the short route crosses it from 1 to 4. Trying only the listed order gives 8 + 9 = 17, and a negative weight for E.

### Why it is correct

The shortest route through E is now exactly the target. A route without E is as long as it was before E was turned down, and all of those were over the target. So the target is the shortest distance.

E's weight is always allowed. At weight 1 the route was at most the target, so E gets at least 1, and never more than the target.

The edges after E stay at the largest weight. On the fourth example, setting F to 1 opens a route of length 3.

### Cost

Say there are `m` unknown edges, `E` edges and `V` nodes. One search with a heap takes O(E log V), and there may be `m` of them. That is O(m × E log V) time. The graph, the weights and the heap take O(E) space. With 100 nodes there can be 4,950 unknown edges, so that is thousands of searches.

## Binary search for the edge that makes the difference

The walk above measures every count of edges until one passes the target. But the distance never rises as more edges are turned down. So the counts split into two parts: first those over the target, then those that aren't.

One measurement in the middle settles a whole side. If the distance is over the target, every smaller count is over it too. If it isn't, every larger count comes too late to be the first. The picture below finds E again on the same graph.

<figure data-figure="halve-count"></figure>

Halving the range like this is called binary search on the answer. Here the answer is a count: how many edges to turn down. Once the first count is found, set its last edge exactly as before.

### Check the extremes first

The search assumes that some count works, so both checks at the start must stay. Take three nodes with a known edge of weight 3 from start to end, and target 5. That distance can never be more than 3. Without the first check, the code would still pick an edge and give it a negative weight.

Two edges at the largest weight add up to 4 × 10^9, which is too big for a 32-bit integer. Keep distances in 64 bits.

### Cost

The search halves `m` counts, so it needs about log m measurements, 13 at most here instead of 4,950. That is O(E log V × log m) time and O(E) space.
