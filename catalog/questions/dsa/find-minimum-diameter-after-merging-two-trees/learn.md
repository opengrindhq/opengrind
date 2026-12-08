## Pattern

Reduce each part to a couple of numbers, then combine them with a short formula.

## Key insight

Joining two trees creates one new path through the new edge. The longest path through that edge is the farthest node on one side plus the new edge plus the farthest node on the other side. The best place to join in a tree is its centre, where the farthest distance is smallest, and that distance is half the diameter rounded up. So the answer is the largest of the two diameters and the sum of the two rounded halves plus one.

## Questions that lead there

1. If you join at a node, what is the longest path that uses the new edge?
2. Which node in a tree keeps its farthest node closest?
3. How far is that node from the farthest node, in terms of the tree's diameter?
4. Is a longest path that does not cross the new edge still a problem?
5. Given that, what three numbers do you compare?

## Traps

- **Rounding half the diameter down.** Ask: "A tree with one edge: how far is its centre from either end?" Let them run `one-edge-each`.
- **Assuming the join adds one to the larger tree.** Ask: "If you join a single node to the middle of a long path, does the longest path grow?" Let them run `path-plus-single`.
- **Joining at a leaf.** Ask: "Where does a star's farthest distance become smallest?" Let them run `star-vs-path`.

## Prerequisites

- Trees and breadth-first walks.
- Diameter of a tree, found with two walks.
- Reasoning about the longest path through a single new edge.
