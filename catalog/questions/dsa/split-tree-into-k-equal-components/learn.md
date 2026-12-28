## Pattern

A bottom-up walk of a tree, where each node hands its parent the number of nodes below it.

## Key insight

Whether an edge can be cut depends only on how many nodes are below it. If that number is a multiple of n / k, whole pieces can fill both sides and the edge can go. The answer is true when exactly k - 1 edges pass.

## Questions that lead there

1. Show `question`. How many nodes must each piece hold? What if k doesn't divide n?
2. How many edges must you remove to get exactly k pieces?
3. How would you find them with no cleverness at all? Show `every-set`, then step through it.
4. Every pair with the edge between nodes 0 and 1 failed. What do those pairs have in common?
5. Pick one edge and cut it. What must be true of the number of nodes on each side? Why is one side enough to check?
6. Four nodes are past the edge between nodes 0 and 2, and a piece holds two. Is that edge allowed? Show `each-edge`, then step through it.
7. Counting past every edge repeats work. What could a node learn from the nodes just below it?
8. In what order must you take the nodes? Show `one-pass`, then step through it.
9. When a piece is cut off, why does its count still go up to the parent?
10. You found k - 1 edges. Why must every piece now have exactly the right size?
11. What if you find fewer? Show `too-few`, then step through it.

## Traps

- **Asking for exactly one piece below an edge.** Ask: "What if there is another cut further down?" Let them run `nested-cut-trap`.
- **Counting node 0 as a cut.** Ask: "Which edge is above node 0?" Let them run `pair-one-part`.
- **Taking a parent before its children.** Ask: "Is this count complete yet?" Let them run `path-four-halves`.
- **Forgetting to check that k divides n.** Ask: "Five nodes, two pieces: how big is each?" Rounding down gives a size that the pieces can't all have.
- **Walking the tree with recursion.** Ask how deep the calls go on a path of 100,000 nodes, and what holds them.

## Prerequisites

- Trees, parents and children, and a walk that keeps its own list of nodes to visit.
- Multiples and remainders.
