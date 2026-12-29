## Remove each road and search

A map can hold a huge number of closed walks. Following every route until it comes home would take far too long. We need to find the lightest without walking them all.

### What a closed walk is made of

A closed walk may pass through a vertex twice, like a figure of eight. But then it splits there into smaller closed walks. Each of those is lighter, since every road weighs at least 1. So the lightest closed walk visits no vertex twice, apart from coming home. That is a cycle.

Now take any road `u`–`v` out of a cycle. The other roads still lead from `u` to `v`. They are a way back that doesn't use the road.

<figure data-figure="one-road-out"></figure>

This gives us the plan. The lightest cycle through a road is the road's weight plus its cheapest way back.

### Give every road a turn

We don't know which roads are in the best cycle, so try them all. For each road:

1. Leave it out.
2. Find the cheapest way from `u` to `v` on the other roads. Weights are never negative, so this is Dijkstra's algorithm: always go on from the vertex that is cheapest to reach so far.
3. Add the road's weight, and keep the total if it is the smallest yet.

The picture below runs this on the first example. Watch the "way back" column, and what happens at the dead end.

<figure data-figure="every-road"></figure>

If no road has a way back, the map has no cycle. Then `best` is still `-1`, and that is what we return.

### Why it's correct

**No total is too small.** The cheapest way back never visits a vertex twice, and it doesn't use the road we took out. So the two together really are a closed walk with that total.

**The best one is measured.** The lightest cycle has at least one road, and that road gets its turn. The rest of the cycle is one way back, so the cheapest way back costs no more. The total for that road is at most the weight of the lightest cycle. It can't be less, so it is equal.

### Traps

**Counting roads instead of adding weights.** Breadth-first search finds the way back with the fewest roads. That can be the expensive one. In the first example the heavy road is a shortcut, so the search takes it every time it can. It never measures the round of four light roads, and returns 13 instead of 10. On `hub-shortcuts` it returns 1001, and the answer is 4.

**Leaving the road in.** Then a road can be its own way back. If no other way round is cheaper, it counts as a closed walk of twice its weight. `two-cities` has a single road of weight 1000 and no closed walk. This mistake returns 2000.

### Cost

Let `m` be the number of roads. One search costs O((n + m) log n): it looks along each road at most twice, and the heap adds the log. There is one search for each road, so the time is O(m × (n + m) log n). With 1,000 vertices and 1,000 roads, that is a few tens of millions of steps.

The neighbour lists, the costs and the heap take O(n + m) space.
