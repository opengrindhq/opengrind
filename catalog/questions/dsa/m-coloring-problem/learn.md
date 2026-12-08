## Pattern

Build a valid answer one piece at a time, and step back when a piece cannot fit.

## Key insight

A vertex can take a color only if none of its painted neighbors has it. Colors nobody has used are interchangeable, so one fresh color is enough to try, and a dead end means undoing the last choice that still has another option.

## Questions that lead there

1. What is the smallest search you could write, and how many colorings does it check for 20 vertices?
2. When you paint vertex 3, which vertices can already constrain it?
3. If vertex 2 has no legal color, what do you change, and what do you leave alone?
4. Suppose two colors have not been used yet. Does the order you try them change the answer?
5. Does it matter which end of an edge the input lists first?

## Traps

- **Choosing the lowest color and never reconsidering.** Ask: "If vertex 0 took a different color, would the answer change?" Let them run `crown-trap`.
- **Only one end of an edge is recorded.** Ask what happens to vertex 1 when the edge is written as 0 then 1. Let them run `one-edge-one-color`.
- **Forgetting that the graph can be split.** Ask what happens to a second, separate piece. Let them run `split-two-colors`.
- **Odd cycles.** Ask why a ring of five needs three colors. Let them run `odd-cycle-two`.

## Prerequisites

- Recursion, and how a call returns true or false to its caller.
- Adjacency lists for an undirected graph.
- The idea of a search tree, and of pruning a branch once it cannot succeed.
