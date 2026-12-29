## Check every trio of nodes

There are two jobs here: find the trios, and work out how many edges leave each one. Start with the second job, because both approaches need it.

Counting the edges that leave one trio looks like a search through the whole edge list. The node degrees make it a sum. A node's degree is the number of edges at that node. The picture below lists the edges at each node of one trio.

<figure data-figure="edge-ends"></figure>

Adding the three degrees counts each inner edge twice, once from each end. A trio always has three inner edges, so that is always 6 too many. So a trio's degree is `deg[a] + deg[b] + deg[c] - 6`.

Now find the trios. The simplest way is to take every set of three nodes and check that all three pairs are joined. A grid of true and false values, `linked`, answers "are these two joined?" in one step.

The picture below does this on the fourth example. Watch how many cells get crossed out.

<figure data-figure="every-trio"></figure>

It is correct, because every set is tested or has a pair with no edge. Writing the nodes in increasing order means each set comes up once.

But 400 nodes make about 10.6 million sets of three. That is O(n³) time and O(n²) space for `linked`. In the picture, seven of the nine sets tested were not trios at all.

## Scan the neighbors of each edge's end

A trio always contains an edge. So start from an edge that exists, `u–v`, and look only for the third node.

That node must be joined to `u`, so it is one of `u`'s neighbors. It must also be joined to `v`, which is one lookup. No other node needs a look.

An edge can have several third nodes. In its trios, `deg[u]` and `deg[v]` stay the same, and only the third degree changes. So the cheapest trio on this edge uses the third node with the lowest degree.

This is why each neighbor list is sorted by degree first. The first neighbor also joined to `v` is the cheapest one, and the scan can stop there.

The picture below takes the edges one at a time. Watch the row at the bottom. Orange neighbors failed the lookup, the green one passed, and the grey ones were never looked at.

<figure data-figure="cheapest-third"></figure>

Edge 1–3 shows the point of the sort. Nodes 4 and 2 are both joined to 1 and 3, but 4 has the lower degree and comes first. Its trio has degree 2. Node 2 would give 3.

### Why nothing is missed

Take the trio with the lowest degree. When the loop reaches any of its edges, the scan finds a third node at least as cheap as the one in that trio. So `best` gets down to the lowest degree. It never goes below, because every value comes from a real trio.

If no edge finds a third node, `best` keeps its starting value, -1. That is the answer the question asks for.

One trio isn't enough. In the fourth example, edge 1–2 gives a trio of degree 3 first, and the answer is 2. Stopping at the first neighbor in any other order is wrong too. With unsorted lists, the `dense-random` test returns 531 instead of 521.

### Cost

With `m` edges, each scan reads at most `n` neighbors, so this is O(n × m) time. Sorting the lists costs less than that. The lists and the lookups take O(n²) space.

The worst case is a graph with many edges and no trio, where no scan can stop early. Split 400 nodes into two halves and join every node to the whole other half. That makes 40,000 scans of 200 neighbors, or 8 million lookups.

When trios are common, the early stop saves nearly everything. With every pair of 400 nodes joined, the scans need about 80,000 lookups in total. Checking every set needs 10.6 million.
