## Walk from every vertex

A tree with 100,000 vertices has about 5 billion pairs. Every good one needs its path added up.

The plain way takes one start at a time. Walk from it along type 1 edges only, and keep the distance to each vertex reached. Add the distances to vertices with a larger number, so no pair counts twice.

The picture below does this on the first example. Solid edges have type 1, and the dashed edge has type 0. Each step fills one row of the grid of pairs.

<figure data-figure="every-start"></figure>

It is correct, because every pair gets its own cell. But `n` walks of up to `n` vertices take O(n²) time, with O(n) space for the distances. The waste is easy to see: the edge between 1 and 2 is crossed by the walks from 1, 2 and 3.

## Split each type 1 edge

So don't add up pair by pair. Add up edge by edge.

A path's weight is the sum of its edges. So the answer is also the sum, over all edges, of the edge's weight times the number of good pairs that use it. We only have to count those pairs.

First, split the vertices into groups. Two vertices are in the same group when type 1 edges alone connect them. So a pair is good exactly when both its ends are in one group.

Now remove one type 1 edge. Its group falls into two sides, and a path uses the edge exactly when its ends are on different sides. The picture below moves to the fourth example, a larger tree, and counts those pairs for the edge between 1 and 2.

<figure data-figure="one-edge"></figure>

The number of pairs is one side times the other. So each edge adds `weight × below × above`, and no path is ever walked.

### Finding the groups

We need the size of each group, and the number of vertices on one side of each edge. One walk per group gives us both.

The walk uses a stack, a pile where the last vertex put on is the first taken off. Watch two things below. The walk never crosses the dashed edge, and every vertex is written after its parent.

<figure data-figure="walk-groups"></figure>

### Counting the two sides

Call the number of vertices at or below a vertex, inside its group, its subtree size. For the edge above that vertex, this is the `below` side. The rest of the group is the `above` side.

Read the order from the back. Every child then comes before its parent, so a vertex's size is complete when its turn comes. The picture below counts one edge at a time and passes each size up.

<figure data-figure="split-edges"></figure>

The five edges add 4, 16, 18, 8 and 5, which makes 51. No path was walked to find it.

### Why it is correct

Take any good pair. Its path crosses each of its edges once and no other edge. So the pair is counted once at each edge of its path, and those weights add up to the path's weight. A pair that isn't good has its ends in different groups, so no edge counts it.

The usual slip is `above = n - below`, which uses the whole tree. On the fourth example that also counts pairs across the dashed edge, and gives 108.

The total can pass 10^17, so take the remainder after each edge. In C++ and Java, multiply in 64 bits: one edge alone can add 2.5 × 10^12.

### Cost

Each vertex is taken once by a walk and once by the count. Each edge is looked at twice, once from each end. That is O(n) time. The neighbour lists, the order and the sizes take O(n) space.
