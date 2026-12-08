## Walk and keep the route

First, build a neighbour list for each vertex. Read the edges in order, and for each edge `[a, b]` add `b` to the list of `a` and `a` to the list of `b`. The lists are in the order the statement asks for, so the walk tries neighbours in that order.

Now walk. Keep the route as a list of the vertices you are standing on, along with how many neighbours of the last vertex you have tried. Look at the last vertex. If it is `target`, stop. If it still has an untried neighbour, try it: when that neighbour is new, enter it and add it to the route. If the last vertex has no untried neighbours left, remove it from the route, which steps back to the vertex before it.

Each vertex is entered once, and each neighbour list is read once. So the time is O(n + m), where `m` is the number of edges, and the space is O(n + m) for the neighbour lists, the visited flags and the route.

Stopping at the first arrival matters. The answer is the route the walk is on at that moment, not the shortest route to `target`.

Walkthrough on example-1: `n = 5`, edges `[0, 1]`, `[0, 2]`, `[1, 3]`, `[2, 4]`, `[3, 4]`, with start 0 and target 4.

| Step | Route (first to last) | What happens |
|---|---|---|
| 1 | 0 | Neighbour 1 is new: enter it. |
| 2 | 0, 1 | Neighbour 0 is visited; neighbour 3 is new: enter it. |
| 3 | 0, 1, 3 | Neighbour 1 is visited; neighbour 4 is new: enter it. |
| 4 | 0, 1, 3, 4 | 4 is the target: stop. |

The route read from the target back to the start is [4, 3, 1, 0].
