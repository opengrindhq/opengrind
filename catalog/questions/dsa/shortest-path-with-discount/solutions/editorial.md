## Try every edge as the discount

We have one coupon, but we don't know which edge deserves it. Halving an edge can also change which route is cheapest.

The simplest way is to try them all. Find the least total with no coupon. Then halve one edge, search the whole graph again, put the edge back, and move to the next. Keep the least total seen.

The picture below does this on the first example. Watch the last column: it depends on which edge got the coupon.

<figure data-figure="every-edge"></figure>

It is correct, because the best walk spends the coupon on some edge, and every edge gets a turn. But each turn is a full search. With `M` edges and `N` nodes, that is O(M × (N + M) × log N) time. For 200,000 edges it means 200,000 searches of the whole graph, which is far too slow. The space is O(N + M), for the graph and the costs.

## Dijkstra on two layers

Could we search once with no coupon, then halve an edge on the route we found? The picture below tries that on the test `wrong-path-trap`.

<figure data-figure="plain-route"></figure>

It answers 15, and the right answer is 10. The coupon can make a costlier route the cheapest one. So the search itself has to decide where to spend it.

For that, the search must know whether the coupon is still there. Two walks can stand on the same node and have different choices ahead. So a place in the search is a node together with the coupon: left, or used. That gives two copies of the graph, called layers.

<figure data-figure="two-copies"></figure>

Now every walk with a coupon is a plain walk through these two copies. Its cost is the sum of its arrows, with nothing special to remember. So we need the cheapest route from node 1 in the upper copy to node `n` in either copy.

No arrow costs less than 0, so Dijkstra's algorithm finds it. Keep the best cost found for each place. Put each new cost in a min-heap, which hands back the smallest one waiting. Take that place, and try its arrows.

In the picture below, watch node 3. It is reached at 2 with the coupon used, and at 5 with the coupon left. The 5 leads to the answer.

<figure data-figure="walk"></figure>

### Why it is correct, and what breaks it

The first time a place is taken, its cost is final. Everything still waiting costs the same or more, and no arrow makes a walk cheaper. When a lower cost is written, the old entry stays in the heap. It comes out later, no longer matches the best cost, and is skipped.

Keeping one cost for each node breaks this. On `example-1`, node 3 would keep only the 2 and throw away the 5. The answer would be 11, not 9.

At the end, take the smaller of node `n`'s two costs. The upper one is the best walk that never spends the coupon.

### Cost

Two copies make `2N` places and at most `3M` arrows: two at full price and one at half price for each edge. Each arrow is tried at most once and adds at most one heap entry. A heap step costs O(log N), so the time is O((N + M) × log N). The graph, the costs and the heap take O(N + M) space.
