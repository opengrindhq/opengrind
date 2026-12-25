## Walk up from each apple

The walk can collect the apples in many orders, and trying them all is hopeless. So forget the order. Ask instead which edges the walk has to cross.

A tree has only one path between two vertices. To reach an apple from vertex 0, every edge on its path must be crossed, and crossed again to come home.

So find those edges directly. First walk the tree outward from vertex 0 and note each vertex's parent, the next vertex on the way back. Then climb from each apple to vertex 0. Write down each edge by its lower vertex, in a set, so an edge shared by two apples is counted once. The answer is two seconds for each edge in the set.

The picture below does this on the fourth example. Watch the climb from vertex 4: only its first edge is new.

<figure data-figure="climb"></figure>

This is correct, but climbs repeat each other. On a line of 100,000 vertices with an apple on every one, they add up to about 5 billion steps. That is O(n · depth) time, or O(n²) on a line, and O(n) space.

## Check each branch once, from the far end back

The climbs repeat because each apple asks about the same edges again. Turn the question around and ask each edge once: is there an apple past it?

<figure data-figure="far-side"></figure>

If there is, two crossings are needed, and two are enough. The walk goes in, collects everything on that side, and comes out. If there is none, the walk never goes there. So **the answer is two seconds for every edge with an apple past it.**

Everything below an edge, seen from vertex 0, is a **subtree**. Call a vertex needed if its subtree holds an apple. That is true when the vertex has an apple itself, or when one of its children is needed. So a vertex can answer once all its children have.

That gives the order of work. Walk outward from vertex 0, nearest vertices first (breadth-first search), and keep the order. Every parent comes before its children, so going through the order backwards settles the children first. Each needed vertex except vertex 0 adds two seconds for the edge above it, and marks its parent as needed.

In the picture below, watch the blue move up the tree, and watch vertex 6 get left out.

<figure data-figure="settle"></figure>

Vertex 2 was marked twice, by vertices 4 and 3, but it paid for its own edge once. That is the work the climbs repeated.

### Why it's correct

When a vertex's turn comes, all its children have had theirs, so its mark is final. It is marked exactly when an apple lies in its subtree. A walk through each marked branch in turn crosses every paid edge exactly twice, so the total can be reached. No walk can do better, because each of those edges is the only way to some apple.

### Near misses

**Looking only at an edge's two ends.** On `shared-path`, the edge from 0 to 1 has no apple at either end, but both apples lie past it. Counting only edges next to an apple gives 4, not 6.

**Going by vertex number.** A parent can have a larger number than its child. In the first example, vertex 1 hangs from vertex 2. Counting down from the largest number checks vertex 2 before vertex 1 has marked it, and returns 2, not 4.

**Recursion.** A recursive walk from vertex 0 (post-order depth-first search) gives the same answer. But on a line of 100,000 vertices it nests 100,000 calls. Our runner allows that; Python on its own stops at about 1,000. The stored order needs no nesting.

### Cost

Finding the order looks at each edge from both ends, and the pass back checks each vertex once. That is O(n) time. The neighbour lists, parents, order and marks take O(n) space.
