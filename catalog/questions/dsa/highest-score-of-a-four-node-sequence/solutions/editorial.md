## Try every neighbour pair on every edge

A sequence has four nodes in a row, and any of them could come first. Trying every start and walking three edges repeats a lot of work.

It is easier to start from the middle. Every sequence `x, u, v, y` has one middle edge, `u` to `v`. Fix that edge, and only the two ends are left to choose. `x` is a neighbour of `u`, and `y` is a neighbour of `v`.

So take each edge as the middle and try every pair of ends. Skip a pair when `x` is `v`, when `y` is `u`, or when `x` and `y` are the same node.

The picture below runs this on the first example, one edge at a time. Each list holds the possible ends.

<figure data-figure="every-end"></figure>

The code takes each edge both ways round. The second way finds the same sequences backwards, so it changes nothing and at most doubles the work.

No sequence is missed, because each one has a middle edge. But one node can have a lot of neighbours. If `d` is the most neighbours any node has, this takes O(m × d²) time for `m` edges, and O(n + m) space for the neighbour lists.

Picture a hub, one node joined to 50,000 others. Each of its 50,000 edges goes through all 50,000 neighbours again. That is about 2.5 billion steps.

## Keep the top three neighbours of each node

With the middle edge fixed, we want the highest-scoring neighbour at each end. Most neighbours never have a chance. The only question is how many we must keep.

Look at the end next to `u`. What can stop a neighbour of `u` from standing there? Only being used already, and only two places can use it: the other middle node `v`, and the other end `y`.

The picture below rules them out one at a time, for the middle edge 0–1.

<figure data-figure="three-enough"></figure>

Two nodes at most are ruled out, so one of the best three is always free. That makes three neighbours enough for each node.

So order each node's neighbours by score, keep the first three, and run the same loop over the edges. The picture below does this on the fourth example. Watch the crossed out and green nodes: where a node has three, the two used places still leave one free.

<figure data-figure="three-kept"></figure>

### Why nothing is lost

Take any valid sequence `x, u, v, y`, and say `x` is not in the top three of `u`. One of those three is neither `v` nor `y`. Put it in place of `x`. The sequence is still valid, and its score is at least as high.

The same swap works for `y`. So some best sequence uses only kept neighbours, and the loop finds it.

Keeping two is not enough. In the fourth example, the two best neighbours of node 0 are 1 and 2. With 0 and 1 in the middle, node 1 is used. Node 2 is also the best end for node 1. No other middle edge finds two free ends either, so keeping two returns -1 instead of 28.

If fewer than three neighbours exist, we keep them all, and nothing is lost there either.

### Cost

Each edge appears in two neighbour lists, so sorting all the lists takes O(m log m) time. Building them takes O(n + m).

After that, each edge tries at most 3 × 3 pairs of ends each way round. That is constant work, even at a hub. The total is O(n + m log m) time and O(n + m) space.
