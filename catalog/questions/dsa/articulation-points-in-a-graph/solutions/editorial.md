## Remove each vertex and count

You can't judge a vertex by its number of edges. A corner of a triangle has two edges, yet the other two corners stay joined without it. What matters is whether the rest of the graph has another way round.

So test it directly. Count the pieces of the whole graph. Then take each vertex out in turn and count again. If the count went up, that vertex is in the answer.

The picture below does this on a graph of four vertices, one vertex at each step.

<figure data-figure="remove-each"></figure>

It is correct, because it does exactly what the question asks. But each count searches the whole graph. With `V` vertices and `E` edges, that is O(V × (V + E)) time. At 10,000 of each, it is about 200 million steps, too slow for the limit. The space is O(V + E).

## Low-link walk

When a vertex goes, a part of the graph is cut off only if every way out of it went through that vertex. One depth-first walk can check this for every vertex.

Start at a vertex, and always go deeper before trying the next edge. Give each vertex a number when the walk first reaches it. The vertices between the start and where you stand are the path, and a smaller number on the path means higher up. A vertex first reached from `v` is a child of `v`.

Say the walk goes from `v` down to a child. When that child is finished, ask one question. Can the child, or anything below it, get back above `v`?

To answer it, each vertex keeps a low: the smallest number its part can get back to over one edge up. It starts as the vertex's own number. It falls in two ways:

- The vertex has another edge to one higher on the path. Take that vertex's number, if it is smaller.
- A child is finished. Take the child's low, if it is smaller.

If a child's low is at least the number of `v`, its part can't get above `v`. So `v` is in the answer. The picture below runs this on the fourth example. Each time a child finishes, watch the two cells that are compared.

<figure data-figure="one-walk"></figure>

### Why equal counts

In the picture, the child of vertex 1 finishes with a low equal to the number of 1. Its part has a loop back to 1 itself. But that edge disappears together with vertex 1, so the part is still cut off. Testing with `>` misses this vertex in the test `tail-cycle`.

### The start needs its own rule

Nothing is above the start, so no child can ever get above it. The comparison would put every start with a child in the answer.

Count its children in the walk instead. If an edge joined the parts below two children, the walk would have crossed it while inside the first part. Then the second child would not be a new child. So two or more children means separate parts that only the start joins. With one child, everything else stays together without the start.

The picture below shows a start with three edges but only two children.

<figure data-figure="start-vertex"></figure>

A graph in several pieces needs a new walk from every vertex not reached yet, each with its own start.

### Take the number, not the low

When the walk meets a vertex it already reached, use that vertex's number. Its low may come from an edge above it, and a route there passes through the vertex itself. In the test `two-loops`, two triangles share vertex 2. Taking the low there makes the second triangle look as if it gets past 2, and the answer is missed.

### Cost

Each vertex is entered once, and each edge is looked at from both ends. That is O(V + E) time. The lists of neighbours take O(V + E) space, and the calls go at most `V` deep. This is Tarjan's low-link algorithm.
