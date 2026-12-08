## Try every coloring

Give each vertex each of the `m` colors, in every combination. For each combination, check every edge. If no edge joins two vertices of the same color, the answer is yes. This is correct, but the number of combinations is `m` to the power `n`, which grows far too fast. Time is O(m^n times the number of edges).

## Paint in order and undo dead ends

Paint the vertices in order, from 0 to n-1. A vertex may take a color only if no neighbor already painted has that color. If every vertex gets a color, the answer is yes.

If a vertex has no legal color, undo the paint on the previous vertex and try its next color. This is the only way a dead end gets fixed, and it is what makes the search finish.

One rule cuts most of the work. Colors not used so far are interchangeable. If the vertices painted so far use `used` colors, a vertex only needs to try the colors `0` to `used`, plus the single fresh color `used`. Trying a second fresh color gives the same search again, with two names swapped.

Walk through the square `n = 4`, edges 0-1, 1-2, 2-3, 3-0, with `m = 2`:

- Vertex 0 takes color 0. Nothing is used yet, so only color 0 is tried.
- Vertex 1 is a neighbor of 0, so it takes color 1.
- Vertex 2 is a neighbor of 1 only, so it takes color 0.
- Vertex 3 is a neighbor of 2 and 0, which are both color 0, so it takes color 1.
- All four are painted: the answer is yes.

Time is exponential in the worst case, but the symmetry rule and early dead-end checks keep the real search small for 20 vertices. Space is O(n) for the colors and the neighbor lists.
