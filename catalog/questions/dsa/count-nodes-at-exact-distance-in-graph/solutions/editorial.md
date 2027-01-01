## Read every edge, once for each step

There can be many routes between two nodes. The distance is the length of the shortest one, so the first route you find may not do.

Start with what is certain. Node `S` is at distance 0. Every node at distance 1 shares an edge with `S`. Every node at distance 2 shares an edge with a node at distance 1, and so on.

So work in rounds. Each round reads the whole list of edges. When one end is at distance `d` and the other has no distance yet, the other end gets `d + 1`. After `T` rounds, count the nodes at distance `T`.

The picture below runs this on the third example. Watch the columns of the edge table: every round reads all seven edges, and the grey ones told us nothing new.

<figure data-figure="rounds"></figure>

It is correct, but it repeats itself. In a chain of 3,000 nodes, a query may need almost 3,000 rounds. Each one reads about 3,000 edges to find at most two new nodes. That is about 9 million reads for one query, and there can be 100 queries.

With `M` queries and `E` edges, the time is O(M × n × E). The space is O(n) for the distances.

## Breadth-first search from each start node

Only the edges of nodes that were just reached can lead to a new node. So we shouldn't read the others.

Two changes do this. First, build a list of neighbours for each node, once, before any query. An edge `[u, v]` puts `v` in the list of `u`, and `u` in the list of `v`.

Second, keep the reached nodes in a queue, a line where the first to join is the first to leave. Take the front node `u` and look at its neighbours. Each one without a distance gets `dist[u] + 1` and joins the end of the line.

The picture below runs this on the same example. Watch the colours in the line: nearer nodes always stand in front of farther ones.

<figure data-figure="walk"></figure>

This is breadth-first search, or BFS. When the line is empty, count the nodes whose distance is `T`.

### Why the first distance is the right one

The line begins with distance 0. A node at distance `d` only adds nodes at distance `d + 1`, and they join at the end. So all nodes at distance `d` leave before any at `d + 1`.

That means a node is first reached from the nearest neighbour it has. Any later route to it comes from a node that is just as far or farther, so it can't be shorter. We never change a distance, and no node joins the line twice.

Repeated edges and an edge from a node to itself need no special code. They only lead to a node that already has a distance.

### The trap: following one path to its end

Depth-first search also visits every node once. But it goes as deep as it can before it tries the next neighbour. The picture below shows what that does to the distances.

<figure data-figure="long-way"></figure>

Node 5 is one edge from the start, but the path enters it through nodes 1 and 2. It gets 3 instead of 1, and it keeps that number. So it is counted by mistake.

Another slip is giving unreached nodes distance 0. Then a query with `T = 0` counts them too. Use -1, which no query can ask for.

### Cost

Building the lists takes O(n + E). In one query, each node leaves the line at most once, and each edge is looked at from its two ends. Filling and counting the distances takes O(n).

For `M` queries, that is O(M × (n + E)) time. The space is O(n + E) for the lists, the distances and the line.
