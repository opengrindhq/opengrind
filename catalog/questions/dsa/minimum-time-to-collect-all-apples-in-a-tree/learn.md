## Pattern

Bottom-up pass over a tree: settle the children first, and let each vertex tell its parent one fact.

## Key insight

An edge is crossed twice when an apple lies past it, and never otherwise. Whether one does is known once the vertex below the edge has heard from all its children.

## Questions that lead there

1. Show `question`. Does the order in which you collect the apples matter to the total?
2. To reach the apple at vertex 3, which edges must you cross? Is there any other way?
3. How would you find all the edges you need, one apple at a time? Show `climb`, then step through it.
4. On which steps did the climb learn nothing new? How many steps is that on a line of 100,000 vertices with an apple on every one?
5. Now ask one edge, not one apple. Show `far-side` up to the first edge. How often must the walk cross it, with two apples past it?
6. Show the rest of `far-side`. What does the last edge cost?
7. What must a vertex know about its children to answer for the edge above it?
8. So in what order should the vertices be checked, and how could you get that order? Show `settle`, then step through it.
9. Vertex 0 may be needed too. What does it add to the total, and why?

## Traps

- **Paying only for edges next to an apple.** Ask: "Does an edge with no apple at either end ever get crossed?" Let them run `shared-path`.
- **Paying once per apple for a shared edge.** Ask what one trip through that edge can collect. Let them run `shared-path`.
- **Going by vertex number, not by the order of the walk.** Ask whether a parent always has the smaller number. Let them run `apple-behind-a-hub`.
- **Paying for vertex 0.** It has no edge above it. Let them run `apple-at-root-only`.
- **Recursing down a very long line.** Ask how many calls would be open at once. Let them run `path-deep`.

## Prerequisites

- A tree as a graph: vertices, neighbours, and a parent once a start is chosen.
- Breadth-first search, which reaches every parent before its children.
