## Raise the limit and search again

A path is only as good as its heaviest edge, and there can be far too many paths to score one by one.

So turn the question round. Pick a limit, and allow only the edges of that weight or less. If the source can still reach the target, some path scores no more than the limit. If it can't, every path has a heavier edge.

The answer is the smallest limit that works, and it must be the weight of some edge. So sort the edges by weight. Take each weight as the limit in turn, and search outward from the source each time.

The picture below runs this on the fourth example. Watch the green vertices, which the search reaches, and the rows of the grid.

<figure data-figure="limits"></figure>

The first limit that reaches the target is 7. The direct edge from 0 to 4 weighs 9, so its limit is never tried.

This is correct, but the grid shows the waste. Each search reads every earlier edge again: 15 edge reads here, for only five different edges. With `m` edges there can be `m` searches, and each one costs up to O(n + m). That is O(m × (n + m)) time. With 200,000 edges, that can be 20 billion edge reads. The space is O(n + m).

## Merge groups from lightest edge up

Raising the limit never takes an edge away. Vertices that were joined stay joined. **So keep the groups of joined vertices, and let each new edge merge two of them.** The edge that first puts source and target in one group gives the answer.

### Telling groups apart

Give each vertex a parent in its own group. A vertex that is its own parent is a root, drawn below with no arrow. The root names the group. To find a vertex's group, follow parents up to the root.

For each edge, find the roots of its two ends:

- **Different roots:** point one root at the other. The two groups are now one.
- **The same root:** the ends were already joined, so nothing changes.

Then compare the roots of source and target. This structure is called union-find. The picture below runs it on the same example. Watch the two purple roots until they become one green root.

<figure data-figure="merge"></figure>

Each edge is read once, and the edge of weight 9 is not needed at all.

### Why it is right

Before the edge of weight 7, the source and target were in different groups. So the lighter edges can't make a path between them, and every path scores at least 7. After it, they share a group, and no edge in that group is heavier than 7. So some path scores exactly 7.

Edges of equal weight can come in any order, because the answer is the weight itself. If the edges run out first, no path exists and the answer is `-1`.

The sort is what makes this work. The picture below merges the edges in the order listed, on `input-order-trap`. It meets a heavy edge first and returns 5 instead of 3.

<figure data-figure="list-order"></figure>

A second near-miss is pointing vertex `a` at `b`, instead of root at root. That can pull `a` out of its old group. On `star-hub` it returns `-1`, but the answer is 3.

### Cost

Sorting `m` edges takes O(m log m) time. Each edge then needs four climbs to a root. Each climb also points some of the vertices it passes closer to the root. That keeps climbs short. Over the whole run, a climb averages at most about log `n` steps. Setting up the parents takes O(n) time. The total is O(n + m log(n + m)) time, and the sort is usually the largest part. The parents and the sorted edges take O(n + m) space.
