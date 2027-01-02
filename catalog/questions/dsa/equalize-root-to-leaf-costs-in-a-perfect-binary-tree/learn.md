## Pattern

Working up a tree from the leaves: each node is settled from its two children and hands one number to its parent.

## Key insight

A raise at a node or above it lifts both of its sides, so a gap between them is paid on the cheaper child. After that, one number describes the whole subtree: the node's own cost plus the larger of what its children hold.

## Questions that lead there

1. Show `question`. Which paths change when you raise node 3? Which change when you raise node 6?
2. Costs only go up. What is the least that every path must reach?
3. Show `pay-at-leaves`, then step through it. Where did it pay twice for one thing?
4. Take one node and its two sides. Could a raise above that node ever close the gap between them?
5. So where inside the cheaper side is it best to pay?
6. Show `gap-at-each-node`, then step through it. How many times was each leaf read?
7. Once a node's gap is paid, what can you say about all the paths down from it?
8. Which one number does its parent need? In what order must the nodes be visited so that it's ready?
9. Show `carry-up`, then step through it. Why does each node add the larger of the two, not the smaller?

## Traps

- **Comparing the children's own costs.** Ask: "What must be equal, two nodes or two whole paths?" Let them run `trap-raw-costs`: it gives 2, not 1.
- **Raising the leaves.** Ask what one raise on a shared parent would do. Let them run `cheap-subtree`: it gives 16, not 8.
- **Carrying the smaller side up.** The cheaper child was raised, so both sides now cost the larger amount. `trap-raw-costs` catches it.
- **Forgetting the node's own cost.** A node must add the larger side to its cost, not replace it. `cheap-subtree` catches it: it gives 0.
- **Starting at the root.** The children don't hold their full cost yet. `trap-raw-costs` catches it.

## Prerequisites

- A binary tree stored in an array, where node `i` has children `2 * i` and `2 * i + 1`.
- Adding up costs along a path from the root to a leaf.
