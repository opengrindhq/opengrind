## Pattern

A shortest path where the state is more than the place you are standing.

## Key insight

The walk needs to remember which nodes it has touched, not only where it is. Pair the current node with the set of touched nodes and every step costs one. A breadth-first search over those pairs then finds the shortest complete walk.

## Questions that lead there

1. On a path of three nodes, where should the walk start? Why not the middle?
2. Can the walk pass through a node twice? When would it need to?
3. If you know which nodes you have touched, is your position enough to say what you can do next?
4. How many possible sets of touched nodes are there for twelve nodes?
5. Why does a breadth-first search give the shortest walk here, and what would a depth-first search give?

## Traps

- **Never returning to a node.** Ask: "On a centre with four leaves, can a walk reach every leaf without going back to the centre?" Let them run `star-four-trap`.
- **Starting at one fixed node.** Ask whether the best start depends on the graph. Let them run `centre-start-trap`.

## Prerequisites

- Breadth-first search with a queue.
- Bit masks for sets of up to twelve items.
