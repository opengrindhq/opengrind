## Pattern

One depth-first walk in which each vertex reports how far back up its part of the walk can get. A vertex is judged each time one of its children finishes.

## Key insight

A vertex is in the answer when a part below it has no way to get above it. Number the vertices in the order the walk reaches them, and keep for each a low, the smallest number its part can get back to. A child's low that is at least the vertex's number means the child's part is cut off. The start has nothing above it, so count its children instead: two or more.

## Questions that lead there

1. Show `question`. Which vertices could you lose here without splitting the rest?
2. How would you test one vertex with no cleverness at all? Show `remove-each`, then step through it. Before each step, ask how many pieces will be left.
3. How much work is that for 10,000 vertices and 10,000 edges?
4. Vertex 2 has two edges, and it was safe to remove. What joins its two neighbours without it?
5. Now walk the graph once, going deeper first. You go from a vertex down to a child. What must the child's part have, to survive losing that vertex?
6. Suppose each vertex gets a number when it is first reached. What single number could a vertex report to say how far back up its part can get?
7. Show `one-walk`, then step through it. At each new vertex, ask what its low starts as. Each time a child finishes, ask which two numbers to compare, and what they say.
8. The child of vertex 1 has a low equal to the number of 1. Its part does get back to 1. Is 1 in the answer?
9. What does the comparison say about vertex 0, where the walk starts? Why is that no use?
10. Show `start-vertex`, then step through it. The start has three edges. How many children does it get, and why not three?

## Traps

- **Counting edges.** Ask whether a corner of a triangle matters. Let them run `triangle`.
- **Using > instead of >=.** Ask where a loop back to the vertex itself leads once that vertex is gone. Let them run `tail-cycle`.
- **Leaving out the start.** Ask what happens to the centre of a star. Let them run `star`, then `root-cut`.
- **Taking the low of a vertex already reached.** Ask whose edge that low came from, and what the route there passes through. Let them run `two-loops`.
- **Calling both ends of a bridge cut points.** A bridge is an edge whose removal splits the graph. Ask whether removing an end of a path splits anything. Let them run `path-three`.
- **Vertices alone in their piece.** Ask what removing one does to the count. Let them run `loops-only`.

## Prerequisites

- Graphs stored as a list of neighbours for each vertex.
- Depth-first search with calls, and the tree those calls make.
- Connected components, and counting them.
