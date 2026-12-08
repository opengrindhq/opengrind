## Pattern

Breadth-first search for distances in a tree, plus a choice of which few marked nodes to measure from.

## Key insight

A node is far from the group only if it is far from the farthest marked node. In a tree, that farthest marked node is always one of the two marked nodes that are farthest apart, so two searches from those two decide every node.

## Questions that lead there

1. For one node, which marked node is the hardest to stay within K of?
2. If you only check the nearest marked node, what can go wrong for a node that sits between two far marked nodes?
3. Pick any marked node. Which marked node is farthest from it?
4. If you measure from that farthest node, which marked node is farthest from it?
5. For any node in the tree, could a third marked node be farther than both of those? Why not?
6. How many searches does that take?

## Traps

- **Using the nearest marked node.** Ask: does being close to one marked node make a node close to all of them? Let them run `two-marked-leaves`.
- **Checking only the first marked node.** Ask what happens to the other marked nodes. Let them run `path-two-ends`.
- **Off-by-one on K.** Ask whether a node exactly K away is less than K. Let them run `deep-path-two-marked`.

## Prerequisites

- Breadth-first search for distances.
- Building adjacency lists from an edge list.
- The fact that a tree has exactly one path between any two nodes.
