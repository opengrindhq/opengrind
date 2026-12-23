## Remove each edge and check the rest

A tree plus one extra edge holds exactly one loop. Any edge on that loop can go. But the input is only a list of pairs, and a pair doesn't say whether it is on the loop.

So test it. Take one edge out, then search from node 1: follow its edges, then the edges out of those nodes, until nothing new turns up. If the search still reaches all `n` nodes, the edge can go. If it misses some, that edge was their only link, and it has to stay.

The question wants the last edge in the list that can go. So start at the end of the list and stop at the first edge that passes.

The question's own picture shows only the input. The runs below use the fourth example, whose last two edges are not on the loop. Watch which nodes stay blue.

<figure data-figure="take-out"></figure>

What is left at the end is a tree: `n` nodes, all linked, with `n - 1` edges.

It is correct, but every test builds the graph again and searches all of it. That is O(n) work for each of up to `n` edges, so O(n²) time. The graph takes O(n) space.

## Join nodes in input order with union-find

The slow part is asking the whole graph about each edge. Read the edges in list order instead, and ask a smaller question: did earlier edges already link these two nodes?

If not, the edge links two separate parts, and no loop appears. If so, the edge is a second way between them, and it closes the loop.

A loop can't close until all its edges are there. So **the edge that closes the loop is the last of its edges in the list**, which is the one we want.

To answer the question fast, keep groups of linked nodes. Each node points at a parent in its group. A node that is its own parent is a root, and it names the group. Finding a node's root means following parents to the top.

- **Two different roots:** two groups. Point one root at the other, and they become one group.
- **The same root:** the two nodes are already linked. Return this edge.

This structure is called union-find. The picture below runs it on the same example. Watch the table of parents: each edge joins two groups by changing one root's parent, until one edge has both ends under the same root.

<figure data-figure="join"></figure>

The run stops at `[1, 4]` and never reads the last two edges.

### Why nothing is missed

Every edge before the closing one joined two groups, so none of them could be the end of a loop. The graph has one loop, and the closing edge completes it. So every later edge is off the loop, and removing it would cut some node off.

Two shortcuts look close, and each fails on a test:

- **Return the last edge in the list.** On `last-edge-trap` the last edge, `[3, 4]`, is node 4's only link.
- **Return the first edge whose two ends have both been seen.** Seen is not the same as linked. On `seen-trap`, nodes 3 and 4 have both appeared when `[3, 4]` arrives, but in two separate groups. The edge joins them, and the loop closes later, at `[1, 5]`.

### Cost

Each edge costs two walks up to a root. On the way up, the code points each node it passes at its grandparent, so later walks are shorter. This is called path halving. With it, `n` edges take O(n log n) time at worst, and close to linear in practice. The parents take O(n) space.
