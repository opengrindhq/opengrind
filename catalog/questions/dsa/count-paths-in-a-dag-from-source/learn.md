## Pattern

Counting paths in a directed acyclic graph by passing counts forward along edges, one node after another.

## Key insight

The ways to reach a node are the sum of the ways to reach each node with an edge into it. If every node is handled after all the nodes that point into it, each sum is complete when it is needed. Start with one way at the source and add up every node's count at the end.

## Questions that lead there

1. How many ways reach the source itself? Count the path with no edges.
2. For a node in the middle, which earlier nodes feed into it?
3. Could you use a node's count before one of its feeders is done?
4. What order makes every feeder come first?
5. Once a node's count is final, where does it go?

## Traps

- **Counting only dead ends.** Ask whether a path that stops in the middle is a way. Let them run `middle-node-trap`.
- **Starting from every node.** Ask which nodes the source can reach. Let them run `unreachable-branch`.
- **Forgetting the source.** Ask whether the source is a destination too. Let them run `two-node-chain`.
- **Overflow.** Ask when the modulo should be applied in a fixed-width type. Small graphs never overflow, so only the large test `mod-wrap` checks this.

## Prerequisites

- Adjacency lists and in-degrees.
- Modular arithmetic.
