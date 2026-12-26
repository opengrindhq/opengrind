## Search where free steps go first

The walk with the fewest edges may not need the fewest reversals. A short walk can go against its edges, while a longer one follows them all the way for free.

The most direct method tries every set of edges to reverse, then looks for a path each time. Each edge is either reversed or not, so `m` edges give 2^m sets. With 3,000 edges, that never finishes.

### Give each step a cost

We don't have to choose the edges first. We can walk from the start and pay as we go. A **free step** follows an edge the way it points. A **reversing step** goes against an edge, so that edge must be reversed, and it costs 1.

The picture below walks the first example, with each edge drawn as an arrow. Watch where the cost goes up.

<figure data-figure="step-cost"></figure>

So the answer is the cost of the cheapest walk to the target. That walk has no reason to visit a node twice, so it never needs one edge in both directions. Reverse the edges it went against, and it becomes a path. It works the other way too: any path you get by reversing edges is a walk that costs at most 1 for each edge reversed.

### Take the cheapest node first

Each node keeps the lowest cost found so far. We want to take off the cheapest waiting node every time. Can a plain queue do that, with each cost fixed when the node is found?

The picture below tries it on test `fewest-edges-trap`. Watch node 4, at cost 1, stand in front of node 2, at cost 0.

<figure data-figure="plain-queue"></figure>

It returns 1, and the answer is 0. The queue keeps nodes in the order they were found, not in order of cost.

Now say the cheapest waiting node costs d, and we take it off:

- **A free step gives cost d.** Nothing waiting is cheaper, so the node joins the front.
- **A reversing step gives cost d + 1.** Nothing waiting costs more, so the node joins the back.

The queue stays in order of cost with no sorting. The picture below runs this on the same graph. Watch the blue nodes stay in front of the pink one.

<figure data-figure="free-first"></figure>

A queue with two open ends is a double-ended queue, or deque. This search is called 0-1 BFS: a breadth-first search where each step costs 0 or 1.

### Why it's correct

The queue holds at most two costs, d and d + 1, with the lower one in front. No step makes a walk cheaper. So nothing found later can beat the node at the front, and its cost is final when it is taken off.

A cost can still drop while its node waits. Take the edges 0 → 1, 1 → 2 and 2 → 0, and walk from 0 to 2. A reversing step finds node 2 at cost 1. Then the free step from node 1 lowers it to 0. So don't fix a cost when the node is first found.

Node 2 is then in the queue twice. The second time it comes off, it can't lower any cost, so it does no harm.

If the target is never found, no reversal can join it to the start. Return -1, as on test `target-has-no-edges`.

### Cost

A node joins the queue at most twice. A reversing step can add it, and a later free step can add it once more. Each time it comes off, we look at the edges on both sides of it. So the time is O(n + m), for `n` nodes and `m` edges. The two lists of edges, the costs and the queue take O(n + m) space.
