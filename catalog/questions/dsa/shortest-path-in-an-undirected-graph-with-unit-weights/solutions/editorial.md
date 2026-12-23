## Sweep all edges until nothing changes

A vertex can often be reached by several paths, and the edge list doesn't say which is shortest.

One rule is always safe. If one end of an edge has a known distance, the other end is at most 1 farther. So start vertex 0 at 0 and every other vertex at infinity. Go through the edges, and lower an end whenever the other end offers less. Sweep the whole list again until a sweep changes nothing.

The picture below runs this on the fourth example. Watch vertex 3. It first gets the distance of the long way round the ring, and a second sweep corrects it.

<figure data-figure="sweeps"></figure>

It is correct. Every value written is the length of a real walk, so it is never too low. After `k` sweeps, every vertex at most `k` edges away has its shortest distance.

But the order of the list decides how many sweeps we need. Take a chain of 10,000 vertices, listed from the far end. Each sweep moves the news one vertex along, so that is about 10,000 sweeps over about 10,000 edges: 100 million checks. The time is O(n × E), where E is the number of edges. The space is O(n) for the distances.

The waste is in writing distances too early, then fixing them. We want an order in which the first distance written is already right.

## Breadth-first search from vertex 0

All edges have the same length, so distance is just a count of edges. The vertices one edge away can be found first, then those two away, and so on. Finish the near ones before the far ones, and no later path can be shorter.

A queue keeps that order: vertices leave it in the order they joined. Take the front vertex and look at its neighbors, the vertices one edge away from it. A neighbor with no distance gets the front vertex's distance plus 1 and joins the back. A neighbor that has a distance keeps it.

The picture below runs this on the same graph. Watch the queue: the distances in it never go down from front to back.

<figure data-figure="layers"></figure>

Compare vertex 3 with the sweeps. Here vertex 4 reaches it first, with 2, and nothing has to be corrected. This search by layers is called breadth-first search, or BFS.

### Why the first distance is final

The queue starts with one vertex at distance 0. Taking a vertex at distance `d` only adds vertices at `d + 1`, behind everything already waiting. So vertices leave the queue nearest first. When a vertex is first reached, from distance `d`, every vertex taken later is at `d` or more. None of them can offer less than `d + 1`.

A vertex the search never reaches has no path from vertex 0, so its starting value of -1 is the answer.

### Two near misses

A stack in place of the queue breaks the order. The picture below runs that on the test `triangle-trap`, where vertices 1 and 2 are both one edge from vertex 0.

<figure data-figure="depth-first"></figure>

The other slip is storing each edge from `u` to `v` only. On `edges = [[1, 0], [2, 1]]`, vertex 0 then has no neighbors, and the code returns `[0, -1, -1]`. The answer is `[0, 1, 2]`. Add each edge to the lists of both its ends.

### Cost

Each reached vertex joins the queue once, and each edge is looked at at most twice, once from each end. Setting up the lists touches every vertex and edge, so the time is O(n + E). The neighbor lists take O(n + E) space, and the queue and the distances take O(n).
