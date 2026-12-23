## Pattern

Backtracking: paint one vertex at a time, and undo the last choice when a vertex has no color left.

## Key insight

A color that clashes with a painted neighbor can be skipped, along with every coloring below it. Colors nobody has used yet are alike, so one fresh color is enough to try.

## Questions that lead there

1. Show `question`. What makes a coloring fail?
2. What is the simplest search that can't miss an answer? Show `every-coloring`, then step through it.
3. How many colorings is that for 20 vertices and four colors?
4. In the first two rows, vertices 0 and 1 already clash. When could we have known?
5. Compare the first row with the last one. What is different besides the names of the colors?
6. So which colors does the first vertex really need to try? Show `one-at-a-time`, then step through it.
7. A later vertex has no color left. Is the answer `false`? What would you change first?
8. Show `turn-back`, then step through it. Which choice caused the dead end, and when was it undone?
9. When the search does say `false`, how do you know no coloring was missed?

## Traps

- **Taking the lowest free color and never looking back.** Ask: "Vertex 4 is stuck. Did vertex 1 have to take color 0?" Let them run `crown-trap`.
- **Storing only one end of an edge.** Ask what vertex 1 knows when the edge is written 0, then 1. Let them run `one-edge-one-color`.
- **Assuming the graph is one piece.** Ask what happens to vertices no edge leads to. Let them run `odd-ring-apart`, where the piece that fails is not vertex 0's.
- **Assuming a ring always needs two colors.** Ask why a ring of five needs three. Let them run `odd-cycle-two`.

## Prerequisites

- Recursion, and how a call returns true or false to its caller.
- Neighbor lists for an undirected graph.
