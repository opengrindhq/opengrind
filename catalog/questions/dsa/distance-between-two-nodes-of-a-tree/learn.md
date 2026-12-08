## Pattern

Finding the shortest route between two points in a tree, where every route goes up to a meeting point and back down.

## Key insight

In a tree there is exactly one path between two nodes, and it goes up from each node to the lowest ancestor they share. Once you have the parent of each node, the distance is the two climbs added together.

## Questions that lead there

1. Must the path between two nodes always pass through the root? Think of two children of the same node.
2. Given a node, how would you list the nodes between it and the root?
3. Walk up from one node and remember what you pass. Walking up from the other node, where does it first hit something you remember?
4. How many edges does each climb use, and how do they combine?

## Traps

- **Adding the two depths.** Ask whether the path must reach the root. Let them run `same-subtree`.
- **One node above the other.** Ask what happens when one node is the parent of the other. Let them run `parent-child`.
- **Counting nodes instead of edges.** Ask how many edges join two nodes that are next to each other. Let them run `two-nodes`.

## Prerequisites

- Binary trees, parents and children, and what the root is.
- Breadth-first or depth-first traversal of a tree.
- Hash maps keyed by node.
