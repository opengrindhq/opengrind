## Pattern

Compute one total for a starting point, then update it as you move across one edge at a time.

## Key insight

Moving across one edge changes the distance to every node. The nodes on the far side get one step closer and the rest get one step further. So each neighbour's total differs from its parent's by a fixed amount, which depends only on the size of the part of the tree beyond that edge.

## Questions that lead there

1. Pick one node. How would you add up its distance to every other node?
2. How does that total change when you move to a neighbour? Which nodes get closer, and which get further?
3. How many nodes lie beyond the edge you just crossed?
4. If you root the tree at one node, how can you count the nodes below each node in one pass?
5. Once you know the total at the root, how do you get each child's total from its parent's?
6. How deep does a recursive walk go on a line of 30,000 nodes?

## Traps

- **Passing totals on in label order.** Ask whether a parent's total always exists before its child's is worked out. Let them run `shuffled-path`.
- **Walking recursively on a long line.** Ask how many nested calls a straight line of nodes needs. Let them run `deep-path`.

## Prerequisites

- Trees and rooted trees, with parents and children.
- Breadth-first and depth-first walks, and counting subtree sizes.
