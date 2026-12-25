## Pattern

One depth-first walk in which each vertex reports how far back up its part of the walk can get. An edge is a bridge when the part below it has no other way back.

## Key insight

An edge is a bridge exactly when it is on no cycle. Number the vertices in the order the walk reaches them, and keep for each its low, the smallest number its part can get back to. The edge from a vertex down to a new one is a bridge when the low below is more than the number above.

## Questions that lead there

1. Show `question`. Which edge could you not lose here, and what do the other three have in common?
2. How would you test one edge with no cleverness at all? Show `remove-each`, then step through it. Before each step, ask which vertices the search will miss.
3. Why is a search from vertex 0 alone enough to tell?
4. How much work is that for 10,000 vertices and 10,000 edges?
5. The purple edges were safe to cut. What gives each of them a second route?
6. Now walk the graph once, going deeper first. You go down an edge to a new vertex. What would have to exist below for that edge to be safe?
7. Suppose each vertex gets a number when it is first reached. What single number could a vertex report to say how far back up its part can get?
8. Show `one-walk`, then step through it. At each new vertex, ask what its low starts as. At each finished vertex, ask which two numbers to compare, and what they say about the edge.
9. Vertex 1 finishes with a low equal to the number of vertex 0. Is edge 0–1 a bridge? Why not?
10. Two edges join the same pair. You came down one of them. Is the other a way back? Show `two-copies`, then step through it.
11. How does the code tell the two copies apart? Show `skip-by-vertex`, and ask at which step it goes wrong.

## Traps

- **Skipping every edge to the vertex you came from.** Ask what happens when the same pair is joined twice. Let them run `parallel-trap`, then step through the picture of that mistake.
- **Using >= instead of >.** Ask what an equal low says about the cycle, and whether a square has a bridge. Let them run `square-cycle`.
- **Looking only at dead ends.** Ask whether one edge can hold two triangles together. Let them run `two-triangles`.

## Prerequisites

- Graphs stored as a list of neighbours for each vertex.
- Depth-first search with calls.
- Keeping a minimum over the results from below.
