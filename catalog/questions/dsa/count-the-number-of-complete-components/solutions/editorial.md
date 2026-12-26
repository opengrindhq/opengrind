## Merge vertices and count each group

The links come in any order, so no single link tells you which group it belongs to, or whether that group is complete.

The direct way is to find the groups first, then check every pair inside each one. A group of `k` vertices has `k × (k - 1) / 2` pairs. In the worst case all 50 vertices form one group, with 1,225 pairs. Searching the list of up to 1,225 links for each pair can take about 750,000 looks.

You don't need to look for any pair. No link repeats, so each link in a group fills a different pair. **If a group has as many links as pairs, every pair is filled.** If it has fewer, some pair has no link. So two numbers decide each group: its size and its link count.

### Find the groups

Start with every vertex in its own group. Each vertex points at a parent, and a vertex that is its own parent is a root. The root names the group and keeps its size. For each link, follow parents from both ends to their roots. If the roots differ, point the root of the smaller group at the other root and add the sizes. On a tie, either root will do.

This structure is called union-find. The picture below runs it on the first example. Watch the third link: it merges nothing, but it is still a link of its group.

<figure data-figure="merge"></figure>

### Count the links

Now read the links a second time. Both ends of a link share one root, so either end will do. Add one to the count at that root.

The grid below has a blank cell for each pair inside a group. Watch each link fill a cell of its own.

<figure data-figure="count-links"></figure>

### Compare

Visit every vertex, but stop only at roots, so each group is checked once. Compare its link count with `k × (k - 1) / 2`. The next picture uses `path-trap`, which has a path of three vertices and two lone ones.

<figure data-figure="check-groups"></figure>

Vertices 0 and 2 have no link between them, so the path falls one short. Counting every group would answer 3 here, but the answer is 2. A lone vertex has 0 pairs and 0 links, so it passes with no special case.

### Why one vertex is not enough

A tempting shortcut checks only that one vertex is linked to all the others. The picture below runs it on `star-trap`.

<figure data-figure="one-vertex"></figure>

It returns 1, and the answer is 0. The link count gets this right: four vertices make 6 pairs, and the group has 3 links. It also catches a single missing link among 50 vertices: 1,224 links for 1,225 pairs.

### Cost

Each link is read twice, and each vertex is checked once. Merging the smaller group into the larger keeps the paths to a root short. The search for a root also shortens the path as it goes, so each one takes nearly constant time. For `e` links, that is close to O(n + e) time. The parents, sizes and link counts take O(n) space.
