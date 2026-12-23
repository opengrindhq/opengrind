## Try every coloring

A color that looks fine for one vertex can leave no color for a vertex painted later. So we can't tell a good choice from a bad one by looking at it.

The simplest way is to build every coloring and check it. A coloring gives each vertex one of the `m` colors. It fails if any edge has the same color at both ends.

The picture below runs this on the first example, a triangle with two colors. Compare the rows as they fill in. The last four are the first four with the two colors swapped, in reverse order.

<figure data-figure="every-coloring"></figure>

It is correct, because no coloring is skipped. But each of `n` vertices has `m` choices, so there are `m^n` colorings. Twenty vertices and four colors make about a trillion. Building one takes `n` steps and checking it takes one step per edge. So the time is O(m^n · (n + E)), where `E` is the number of edges. The space is O(n), for the coloring being checked.

## Paint one vertex at a time and turn back

When two joined vertices share a color, every coloring that holds them both fails. So paint the vertices in order, and check each one as it is painted. A color that clashes with a painted neighbor is skipped, along with every coloring below it.

There is more to skip. Two colors that nobody has used yet are alike: any coloring that works with one also works with the other, once the two names are swapped. So a vertex tries the colors already used, plus one fresh color.

The picture below runs both rules on the triangle. The table holds every coloring from before. Watch how many rows each step crosses out.

<figure data-figure="one-at-a-time"></figure>

Painting two vertices and finding the third stuck ruled out all eight colorings, so the answer is `false`.

### Turn back when a vertex is stuck

A vertex with no color left does not mean the answer is `false`. An earlier choice may be to blame. So go back to the last vertex that still has another color to try, and unpaint everything after it.

The picture below shows this on a graph of six vertices. Vertex 1 takes color 0, which is allowed, and vertex 4 pays for it.

<figure data-figure="turn-back"></figure>

A single pass that always takes the lowest free color would stop at vertex 4 and ask for a third color. Two are enough.

This is called backtracking: make a choice, go deeper, then undo it and try the next one. The undo matters. A vertex left painted after a failed try would block its neighbors with a color it no longer has.

### Why nothing is missed

A color is skipped for two reasons only. Either a painted neighbor has it, so it can't work. Or it is a second fresh color, and trying it would repeat the search with two names swapped. Everything else is tried, so `false` means no coloring exists.

Edges work both ways, so each edge goes into the neighbor lists of both its ends. If only `a` knows about `b`, nothing stops `b` from copying the color of `a`. With one edge and one color, that mistake returns `true`.

### Cost

The worst case is still exponential. A vertex has at most `m` choices, and each choice looks at up to `n - 1` neighbors, so the time is O(m^n · n).

In practice the two rules cut far more. Take twenty vertices, all joined to each other, and 19 colors. The first 19 vertices each take the one fresh color, and the last one is stuck. That is 20 calls in all. Without the fresh-color rule, it would paint the first 19 vertices in every order of the 19 colors, about 10^17 ways.

The neighbor lists take O(n + E) space. The colors and the calls in progress add O(n).
