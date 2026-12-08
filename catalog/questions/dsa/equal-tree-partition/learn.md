## Pattern

Compute a value for every subtree in one pass, from the bottom up, then test each subtree against the whole.

## Key insight

Cutting an edge gives two trees, and one of them is a whole subtree. So the two sums match exactly when some subtree has a sum equal to half the whole tree's sum. A subtree's sum is its own value plus its children's sums, so one pass can collect all of them.

## Questions that lead there

1. If you cut one edge, which piece is a subtree you already know about?
2. What must that subtree's sum be for the two pieces to match?
3. How many times would you add up a subtree if you did it again for every edge?
4. Can a node's sum be built from its children's sums instead?
5. In which order do you need to visit the nodes so that the children are done first?
6. Could a cut far below the root be the only one that works?

## Traps

- **Trusting an even total.** Let them run `parity-trap`: the total can be even with no cut that works.
- **Only cutting near the root.** Let them run `deep-cut-trap`: the only good cut is one level under the root.

## Prerequisites

- Binary trees with a left and a right child link.
- Visiting every node with a stack, without recursion.
- Summing values and checking an even total.
