## Try every clearance from zero

One closed edge is enough to block a route. So a route needs a clearance one above its highest level. But there can be far too many routes to compare them all.

Turn the question round. Pick a clearance first, then ask whether `v` can be reached. That is easy to answer. Start at `u`, follow every open edge, and do the same from each new node. This walk is called a breadth-first search.

Now try clearance 0, then 1, then 2, and stop at the first one that works. The picture below does this on the fourth example. Watch which arrows are still red as the clearance rises.

<figure data-figure="every-clearance"></figure>

Clearance 5 still fails, because the edge from node 2 to node 4 has level 5. The level must be below the clearance, not equal to it. So the answer is 6.

If even one above the highest level fails, every edge was open and `v` was still out of reach. The answer is then -1.

This is correct, because no smaller clearance was skipped. But levels go up to a billion. With `n` nodes, `m` edges and highest level `L`, it takes O((n + m) · L) time and O(n + m) space. That is far too slow.

## Halve the clearances up to the highest level

Look at the last row of that picture. The number of nodes reached never drops. Raising the clearance opens edges and never shuts one.

So if a clearance works, every higher one works too. If it fails, every lower one fails too. One try in the middle settles a whole side.

Start `hi` at one above the highest level, where every edge is open. If `v` can't be reached even there, return -1. Otherwise start `lo` at 0 and try the middle, `mid`:

- If `mid` works, the answer is `mid` or lower. Move `hi` onto `mid`.
- If `mid` fails, the answer is higher. Move `lo` to `mid + 1`.

The picture below runs this on the same graph. Watch one try cross out many clearances at once.

<figure data-figure="halve-clearances"></figure>

The first way needed seven tries. This one needs four, after the first check that every edge open is enough. Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A clearance is crossed out for one of two reasons. It fails, or a lower one also works. The smallest clearance that works is neither, so it is never crossed out. When `lo` and `hi` meet, it is the only one left.

### Traps

- **Edges are one-way.** In `one-way-trap`, the only edge at node 2 leaves it, so the answer is -1. Walking edges backwards gives 6.
- **Fewest edges is not the lowest level.** In `dead-end-branch`, the single edge from start to target needs clearance 10. The route with three edges needs only 7.
- **`hi` must be one above the highest level.** In `single-edge`, the only edge has level 5. Starting `hi` at 5 leaves it shut and returns -1, but the answer is 6.

### Cost

One walk visits each node and each edge at most once, so it takes O(n + m) time. The range halves each time, so there are about log L walks. That is O((n + m) log L) time. With levels up to a billion, about 30 walks are enough. The edge lists and the nodes reached take O(n + m) space.

## Halve the whole allowed range

The limits say no level is above 10^9. So `hi` can start at 10^9 + 1 for every graph, without looking for the highest level. The rest is the same search, so it needs no new picture.

It also stops each walk as soon as `v` is taken from the queue. We only need a yes or no.

The cost is about 30 walks every time, even when all the levels are small. On the fourth example that is 30 halvings in place of four. If C is 10^9, the time is O((n + m) log C), with O(n + m) space. In the worst case the two versions cost the same.
