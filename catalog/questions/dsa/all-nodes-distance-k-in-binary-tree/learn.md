## Pattern

Search outward from a starting node, one edge at a time, following links that run both ways.

## Key insight

A tree has no cycles, so once every node knows its parent, the node above `target` is just one more neighbour. The nodes exactly `k` edges away are the last layer of a walk that never steps back.

## Questions that lead there

1. Which nodes can you reach from `target` by going only down? What about the nodes above it?
2. How many neighbours can a node have in this tree?
3. If you could walk from `target` one edge at a time, what would the first step reach?
4. How would you stop the walk from going straight back to the node you came from?
5. After `k` steps, which nodes are you standing on?

## Traps

- **Searching only downward.** Ask where the node above the target goes. Let them run `trap-climb-up`.
- **Keeping every layer.** Ask whether the nodes one step away belong in the answer. Let them run `trap-within-k`.
- **Walking back and forth.** Ask what a step from a child back to its parent reaches. Let them run `trap-walk-back`.

## Prerequisites

- Binary trees and level order.
- A layered walk over a graph, the same idea as breadth-first search.
