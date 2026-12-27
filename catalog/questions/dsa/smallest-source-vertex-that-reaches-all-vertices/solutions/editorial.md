## Search from every vertex

It is easy to check one vertex: search from it and count what it reaches. What we don't know is which vertex to check.

So try them all, smallest first. The first start that reaches all `n` vertices is the answer. If none does, return -1.

The picture below runs this on the fourth example. Each search fills one row of the grid. Watch the first column: vertex 0 is found again by every search.

<figure data-figure="each-start"></figure>

This is correct, because no start is skipped. But each search can cross the whole graph. With `n` vertices and `m` roads, that is O(n × (n + m)) time. At 100,000 vertices and 200,000 roads it can be 30 billion steps. The space is O(n + m), for the roads and one search.

## One pass to find a candidate, then a reversed search

Throwing each search away is the waste. Keep the visited vertices instead, and start a new walk only at a vertex no earlier walk has visited. Now every vertex is visited once.

Always go deeper before trying the next road. This is a depth-first pass. The vertices still open wait on a stack, drawn as the pile. A vertex finishes when none of its roads leads to an unvisited vertex.

The picture below runs the pass on the same example. Watch which vertex leaves the pile last.

<figure data-figure="one-pass"></figure>

### Why the last to finish is the candidate

Suppose some vertex reaches everything. The walk that visits it leaves nothing unvisited, so that walk is the last one.

The start of the last walk reaches every vertex in it, so it reaches that vertex too. From there it reaches everything. And a walk's start is at the bottom of the pile, so it finishes last.

So if any vertex works, the last one to finish works.

### Why the candidate needs a check

That "if" matters. The pass always ends with some vertex, even when no vertex works. The picture below checks the candidate of the third example.

<figure data-figure="check-fails"></figure>

The candidate fails, so no vertex works and the answer is -1.

### From one vertex that works to the smallest

Say the candidate passes. Any vertex that can reach it also reaches everything, by going through it. And a vertex that can't reach it doesn't work. So the vertices that work are exactly those that can reach the candidate.

One search finds them all: start at the candidate and follow every road backwards. The picture below shows both searches, the check first.

<figure data-figure="walk-back"></figure>

Direction matters in the second search. Following the arrows again would mark vertex 0, which reaches only itself.

Here the smallest is the candidate itself. That is always so when walks start in the order 0, 1, 2 and so on. A smaller vertex that works would have started a walk earlier, or been visited by one, and that walk would have been the last. The reversed search keeps the answer right for any starting order, and it finds every vertex that works.

### Cost

The pass visits each vertex once and looks at each road once. So does each of the two searches. That is O(n + m) time. The roads are stored in both directions, so the space is O(n + m).

The code keeps its own stack instead of using recursion. A ring of 100,000 vertices would need 100,000 nested calls.
