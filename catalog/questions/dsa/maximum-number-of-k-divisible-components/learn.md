## Pattern

Walk the tree from the far ends inward, passing a leftover total up to each parent.

## Key insight

Whether an edge can be cut depends only on the nodes below it. If the total below is divisible by k, the piece is finished, and the edge can go. Only the leftover modulo k needs to travel up.

## Questions that lead there

1. Pick one edge. What decides whether you may cut it?
2. Which nodes are on the far side of that edge? Could you know their total without looking at anything else?
3. If that total is divisible by k, what happens to the rest of the tree?
4. If it isn't, what does the parent need to know?
5. Which order lets every child be finished before its parent?
6. What is the answer when you count the finished pieces?

## Traps

- **Counting nodes, not pieces.** Ask: "Does a piece have to be one node?" Let them run `trap-path-sum`.
- **Skipping leaves.** Ask: "Is a single leaf allowed to be its own piece?" Let them run `trap-star-leaves`.
- **Losing the root's piece.** Ask: "After every cut, what piece is left at the root?" Let them run `no-answer-path`.

## Prerequisites

- Trees, parents and children, and a walk that visits children before parents.
- Remainders and modular arithmetic.
