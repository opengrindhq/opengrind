## Walk with an explicit route

The statement tells you how to walk. The hard part is knowing, when you arrive, which of the vertices you visited belong to the route. Some of them were dead ends.

### The plain way

Follow the rules with nothing but the edge list. Each time you stand on a vertex, read the whole list to find its first unvisited neighbour.

You stand on each vertex once when you enter it, and once more each time you step back to it. That is at most `2n` readings of `m` edges, or O(n × m) time. Take 1000 vertices, with every possible edge except those of a `target` that nothing joins. The walk enters 999 vertices and steps back from them all, which is about a billion reads. Most of them look at edges that touch some other vertex, or at neighbours already tried.

### Read each neighbour once

First give every vertex a list of its own neighbours. Read the edges in order. For `[a, b]`, add `b` to the list of `a`, and `a` to the list of `b`. The lists now have the order the statement asks for.

Then keep the route: the vertices from `start` to where you stand. Beside each one, keep how many of its neighbours have been tried. When you step back to a vertex, its list carries on from there. Nothing is tried twice.

Each turn of the loop looks at the last vertex of the route and does one of these:

- It is `target`: stop, and return the route backwards.
- It has an untried neighbour: try the next one. If it is not visited, mark it and add it to the route. If it is, skip it.
- Every neighbour has been tried: drop the vertex, which steps back to the one before it.

The picture below walks from 0 to 5. Watch the route when the walk leaves the dead end at 2: it shrinks, then grows the other way.

<figure data-figure="walk"></figure>

This is depth-first search, with the route kept as a stack: vertices are added and dropped at the same end.

### Why it is correct

A visited vertex stays visited. So a neighbour that was tried once never needs trying again, and carrying on from the count finds the first unvisited neighbour.

Each vertex on the route was entered from the one before it, and a vertex is dropped as soon as we step back from it. So the route always holds the way from `start` to where we stand. If `start` is `target`, the first turn stops with `[start]`.

If the route runs empty, there is no way to `target`. The picture below shows that on the second example.

<figure data-figure="no-route"></figure>

### The shortest route is a trap

A search that spreads out by distance, breadth-first search, finds a route with the fewest edges. The question asks for the one this walk takes. On `shortest-trap` they differ.

<figure data-figure="shortest"></figure>

The other slip is returning the route from `start` to `target`. On `dead-end-first` that gives `[0, 3, 4, 5]`, where `[5, 4, 3, 0]` is expected.

### Cost

Each vertex joins the route at most once. Each edge sits in two lists, and each place in a list is tried at most once. So the time is O(n + m). The lists, the visited marks and the route take O(n + m) space.
