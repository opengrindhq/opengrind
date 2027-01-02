## Walk every route

Finding one shortest route is a known job. Here routes can tie, and an edge counts if any of the tied ones uses it.

The direct way is to walk every route from node `0` to node `n - 1`, never visiting a node twice, and add up each total. Keep the best total so far, and mark the edges of every route that has it. When a route ties the best, add its edges. When a route beats the best, clear the old marks first.

The picture below walks the three routes of the fourth example. Watch the marks: the second route clears some, the third only adds.

<figure data-figure="every-route"></figure>

It is correct, because no route is skipped. But routes multiply. Take a chain of 30 diamonds, where each diamond gives two ways on. It has only 120 edges, and over a billion routes. In a graph where every pair of nodes is joined, the walk takes O(n!) time. The graph's lists and the current route take O(n + m) space, with `m` edges.

## Shortest distances from both ends

Don't list the routes. Ask about one edge at a time.

Take an edge between `a` and `b` with weight `w`. A route that crosses it from `a` to `b` has three parts: get from node `0` to `a`, cross for `w`, then get from `b` to node `n - 1`. Make the first and last parts as short as they can be, and add the three. If the sum is over the best total, no shortest route crosses the edge that way. The same edge can be crossed from `b` to `a`, so work out that sum too.

So every edge asks for the same two kinds of number: a node's distance from the start, and its distance to the end.

One search from node `0` gives all of the first kind. Dijkstra's algorithm fits, as the weights are positive. It always takes the nearest node not yet taken, and that node's distance is then final.

The second kind seems to need a search from every node. But edges cost the same both ways, so a route from a node to the end, walked backwards, is a route from the end to that node. One search from node `n - 1` gives all of those distances at once.

The picture below runs both searches on the same example, first from node `0`, then from node `4`.

<figure data-figure="two-searches"></figure>

Now each edge needs only two sums, read from the two rows. Watch the fourth edge, listed as `[4, 1, 4]`: only the direction from 1 to 4 matches the best total.

<figure data-figure="edge-check"></figure>

### Why it is correct, and what breaks it

Suppose a shortest route uses an edge. Its part before the edge must be as short as possible, or a shorter part would make a better route. The same goes for the part after it. So the sum for that direction is exactly the best total, and the check finds it.

The other way round, a sum equal to the best total describes a real trip that long which crosses the edge. It can't visit a node twice, or cutting out the loop would leave a route below the best total. So it is a shortest route.

Three near-misses fail:

- **Checking one direction.** On `reversed-listing`, the route crosses the first edge from its second node to its first. Trying only the listed direction marks it `false`.
- **Searching from node `0` only.** On `dead-end-branch`, the edge from 1 to 2 is on the shortest route to node 2. But a route that goes on from there to node 3 totals 3, and the best is 2.
- **No route at all.** On `unreachable-end`, the best total is infinity, and so are both sums for every edge. They look equal, so return all `false` before checking.

### Cost

Two searches take O((n + m) log n) time, and the check adds constant work for each edge. The graph's lists, the two lists of distances and the heap take O(n + m) space.

A total can reach about 5 billion, which is too large for a 32-bit integer. Use a 64-bit one in Java and C++.
