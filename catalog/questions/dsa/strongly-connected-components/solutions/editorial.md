## Reach from every vertex

Following an edge is easy. Knowing whether you can come back is the hard part, because the way back may go through many other vertices.

So search from every vertex, and write down which vertices each search arrives at. That fills a grid. The row of `v` says whom `v` reaches, and its column says who reaches `v`. A vertex is in the group of `v` when both say true.

The picture below does this on the fourth example. Each step takes one vertex and compares its row with its column.

<figure data-figure="both-ways"></figure>

It is correct, because it tests the definition directly. But each search can look at the whole graph. With `V` vertices and `E` edges, that is O(V × (V + E)) time. At 5,000 vertices and 100,000 edges it is about 500 million steps. The grid and the edges take O(V² + E) space.

## Tarjan's walk with a stack

Two vertices in a group lie on a loop together. A depth-first walk meets a loop as an edge back to a vertex it has reached and not yet placed in a group. So one walk can find every group.

Always go deeper before trying the next edge. Give each vertex a number when the walk first reaches it. Put it on a stack, the pile of vertices waiting for a group.

Each vertex also keeps a low: the smallest number its part of the walk has an edge back to. It starts as the vertex's own number. It falls in two ways:

- The vertex has an edge to one still waiting. Take that vertex's number, if it is smaller.
- The walk comes back from a new vertex it went on to. Take that vertex's low, if it is smaller.

When a vertex is finished, compare its low with its number. If the low is smaller, the vertex leads back to an earlier one, so it keeps waiting. If they are equal, it is the first vertex reached in its group. Take everything off the stack down to it, and count one group.

The picture below runs this on the same example. Watch the two cells that are compared each time a vertex finishes.

<figure data-figure="one-walk"></figure>

### Why the pile holds exactly the group

Say `v` finishes with its low equal to its number. The walk went from `v` to everything above it in the pile, so `v` reaches all of them.

Each of those finished with a low smaller than its number, or it would have left already. So each leads back to an earlier vertex in the pile. Repeat that, and you arrive at `v`. None of them leads past `v`, because then the low of `v` would be smaller too.

So these vertices all reach each other, and nothing earlier belongs with them. A group like this is called a strongly connected component.

### Skip the closed groups

In the picture, vertex 4 has an edge to vertex 3, which was reached earlier. But 3 is in a closed group, and a closed group has no way out to a vertex still waiting. Using its number would pull the low of 4 down from 4 to 2. Then 4 would never close, and the answer would be 2 instead of 3.

That is why the code keeps `on_stack`. It says in one lookup whether a vertex is still waiting.

### Cost

Each vertex goes on the stack once and comes off once. Each edge is looked at once. That is O(V + E) time. The lists of edges take O(V + E) space, and the calls go at most `V` deep. In Python, the code raises the call limit first, because a loop of 5,000 vertices makes 5,000 nested calls.
