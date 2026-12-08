## Pattern

Shortest path on an implicit graph. Each square is a node, and the knight's eight moves are its edges.

## Key insight

Breadth-first search reaches squares in order of their move count. The first time the target is reached, that count is the fewest possible. The board is endless, so the search is kept to a box around the origin and the target.

## Questions that lead there

1. From the origin, which squares can the knight reach in one move?
2. Which new squares does a second move add?
3. Why must the search go in layers, one move count at a time?
4. How would you stop an endless board from making the search endless?
5. Can you find a quick formula instead, and what would it have to get right?

## Traps

- **Halving the larger distance.** Ask whether every move can gain two squares on the long side. Let them run `diagonal-run`.
- **Forgetting that a target one square away needs more than one move.** Ask how many moves `(0, 1)` takes. Let them run `step-over`.
- **Making the box too narrow.** Ask whether a route could go outside the box spanned by the origin and the target. Let them run `edge-of-range`.

## Prerequisites

- Breadth-first search over a graph, with a queue and a visited set.
- Signed coordinates and how a knight's move changes them.
