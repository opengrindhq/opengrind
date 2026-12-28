## Walk every restricted path

A step is allowed only when it gets nearer to node `n`. But the input never says how near a node is. So we need every node's distance to node `n` before we can judge a single step.

Counting edges is not enough. In the test `hop-count-trap`, node 1 has a direct edge to node 4, but it weighs 10. The way through nodes 2 and 3 has three edges and weighs only 3. Node 2 is nearer than node 1 by weight, though it is farther by edges.

All these distances end at the same node, so measure them from there. Start at node `n`, at distance 0, and work outward. Always settle the unsettled node with the smallest distance so far. Any other way to it passes another unsettled node, which is at least as far. So its distance can't fall.

This is Dijkstra's algorithm. A priority queue, which hands over its smallest item first, says which node is next. In the picture below, watch node 3. Its direct edge gives it 3, then the way through node 4 gives it 2.

<figure data-figure="distances"></figure>

Now each step is easy to judge: the number must go down. The simplest way to count is to walk. From node 1, try every step to a nearer node, and count each arrival at node `n`.

<figure data-figure="every-path"></figure>

The walk can't go in circles, because the distance falls at every step. The path from 1 to 3 to 5 counts too. It weighs 5, and the lightest way weighs 4, but every step still gets nearer.

It is correct, but it finds paths one at a time. In the test `layered-overflow`, 62 nodes make more than a billion paths. There can be about 2^n walks to make, and each stop looks at all of its node's edges, up to `n` of them. With `m` edges, the time is O(m log n + n · 2^n) in the worst case. The space is O(n + m).

The tree shows the waste. Node 4 is reached twice, and the walk from it is done twice. The number of paths from node 4 is the same both times.

## Shortest distances to node n, then count

So count once for each node: how many restricted paths lead from it to node `n`? The first step of such a path goes to some nearer neighbour. The rest is a restricted path from there. So a node's count is the sum of its nearer neighbours' counts.

Those counts must be finished first. Every one belongs to a nearer node, so the order is clear: go through the nodes from nearest to farthest. Node `n` starts with 1, the path that is already there.

Watch node 3 in the picture below. It gets 2 paths, and node 1 then takes both with one addition.

<figure data-figure="counts"></figure>

Filling in small answers in an order that has each one ready when it is needed is called dynamic programming.

### Why it is correct, and what breaks it

Each path has exactly one first step, so it is added through exactly one neighbour. No path is missed, and none is counted twice.

Three slips break it:

- Allowing a step to an equal distance, with `<=` in place of `<`. In `example-4`, node 3 then also adds node 2's count, and the answer comes out as 4, not 3.
- Counting only the lightest paths. In `example-1`, the path through node 3 weighs 6 and the lightest weighs 3. Both are restricted, so the answer is 2, not 1.
- Leaving out the modulo. In `layered-overflow` the count reaches 2 to the 30th, which is over a billion.

### Cost

The search looks at each edge once from each end, and each fall in distance adds one queue entry. A queue operation costs O(log n), so that is O(m log n). Sorting the nodes costs O(n log n), and the counting looks at each edge twice. The graph is connected, so `m` is at least `n - 1`, and the total is O(m log n) time. The lists of edges, the queue and the counts take O(n + m) space.
