## Pattern

Walk the graph once, and watch for a node that is reached a second way.

## Key insight

In a walk, every node is reached from exactly one other node. Along an edge back to a seen node, the only harmless case is the edge you walked in on. Any other edge to a seen node closes a loop.

## Questions that lead there

1. If you visit every node once, how do you know which nodes you have already seen?
2. When you are at a node and see a neighbour you have seen, which neighbour is harmless?
3. Why is the one you walked in on harmless, but another one is not?
4. What if the graph has several separate parts? How do you make sure each one is checked?
5. Does a loop have to be a triangle? What is the shortest loop, and how long can it be?

## Traps

- **Counting edges.** Ask: "Do the loose nodes change whether there is a loop?" Let them run `triangle-with-loose-nodes`.
- **Checking only triangles.** Ask: "Is a square a cycle?" Let them run `square-with-spare-node`.
- **Only the first part.** A walk started at node 0 never sees other parts. Let them run `cycle-on-second-island`.

## Prerequisites

- Graphs as adjacency lists.
- A stack or a queue used to visit nodes.
- Why a walk over a graph can reach a node twice.
