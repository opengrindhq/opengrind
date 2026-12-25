## Pattern

A bottom-up walk of a tree, where each node hands its parent the remainder of everything below it.

## Key insight

Whether an edge can be cut depends only on the total below it. If that total is divisible by k, the piece is finished and the edge can go. If not, the edge must stay, and only the remainder needs to travel up.

## Questions that lead there

1. Show `question`. What must be true of every piece after the cuts?
2. How would you find the best split with no cleverness at all? Show `every-set`, then step through it.
3. Both splits that cut the edge between nodes 1 and 2 failed. What do they have in common?
4. Show `one-edge` up to the edge that may go. What do the values below that edge add up to? What about the rest?
5. Now look at the edge on the right. If you cut it, could more cuts below it ever make those pieces all good? Show the edge that must stay.
6. So which edges would you cut, and how many pieces is that? Show every edge that may go.
7. Adding up everything below every edge repeats work. What could a node learn from the nodes just below it?
8. Does the parent need the whole total, or is something smaller enough?
9. In what order must you take the nodes? Show `count-up`, then step through it.
10. Node 0 has no edge above it. Why does it still count as a piece?

## Traps

- **Checking each node's own value.** Ask: "Can two nodes that both fail make a good piece together?" Let them run `trap-path-sum`.
- **Skipping the leaves.** Ask: "Can a single node at the end of the tree be a piece?" Let them run `trap-star-leaves`.
- **Losing the piece at the top.** Ask: "If you cut nothing, how many pieces are there?" Let them run `no-answer-path`.
- **Taking a parent before its children.** Ask: "Is this remainder complete yet?" Let them run `deep-six`.
- **Adding whole values in 32 bits.** Ask how large the total can get. Let them run `triple-limit`.

## Prerequisites

- Trees, parents and children, and a walk that finishes children before parents.
- Remainders: adding a multiple of k doesn't change the remainder.
