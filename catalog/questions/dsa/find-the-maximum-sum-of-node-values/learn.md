## Pattern

Greedy with one repair: take the best choice at every node, then fix the count of changed nodes at the lowest cost.

## Key insight

Each move switches two nodes, so the number of changed nodes is always even, and a tree lets you change any even set. Take the larger value at every node. If that changes an odd number of nodes, one node takes its smaller value: the one with the smallest gap.

## Questions that lead there

1. Show `question`. Use one edge by hand. Which values change?
2. What happens if you use the same edge twice?
3. How would you find the best sum with no cleverness at all? Show `every-set`, then step through it.
4. How many sets of edges are there for 20,000 nodes?
5. Look at the blue nodes in each row. How many are there? Why never one or three?
6. Two nodes have no edge between them. How can you change just those two?
7. So which sets of nodes can you change? Do the edges still matter?
8. If each node could choose freely, which value would it take? Show `larger-then-repair`, and step through the five nodes.
9. The count of changed nodes is odd. What must give, and at which node? Now show the last step.
10. Why can no other choice lose less?

## Traps

- **Taking every gain.** Ask how many nodes one move changes. Let them run `two-nodes-one-gain`.
- **Looking for the repair only among the nodes that gained.** Ask what it would cost to change one more node. Let them run `five-nodes-cheap-loss`, the test in the picture.
- **Using an edge only when it raises the sum by itself.** Ask what two edges in a row do to the node they share. Let them run `scrambled-path`.
- **Adding up in a 32-bit integer.** Ask how large the sum of 20,000 values near a billion is. Let them run `random-tree`.

## Prerequisites

- XOR, and that using it twice with the same number gives the first value back.
- Trees: there is a path between any two nodes.
- Saying why a greedy choice is safe, at least informally.
