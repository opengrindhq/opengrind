## Pattern

Post-order depth-first search on a tree. Children hand up a short summary, and each node combines the two sides.

## Key insight

The path between two leaves turns at one node, their lowest common ancestor. Its length is one leaf's distance to that node plus the other's. So a node only needs the leaf distances from its left and its right.

## Questions that lead there

1. Show `question`. Which pairs of leaves are close enough, and which are too far?
2. How would you find the leaves near one leaf? What must you know about each node to walk up?
3. Show `from-each-leaf`, then step through it. Why is the total halved at the end?
4. Which nodes were walked more than once?
5. Show `turning-node` up to the path. Where does the path stop climbing? Then show the highest node.
6. If you stand at that node, what do you need to know about each leaf to get the length?
7. So what should a child hand to its parent? What does a leaf hand up?
8. What changes in those numbers on the way to the next parent?
9. Show `hand-up`, then step through it. At node 30, why can leaves 80 and 90 be dropped?
10. Why is no pair counted twice?

## Traps

- **Counting only sums below the limit.** A path of exactly the limit is good. Let them run `exact-distance-trap`.
- **Pairing only leaves with the same parent.** Ask where two leaves with different parents meet. Let them run `cousin-leaves-trap`.
- **Forgetting the link to the parent.** Handing the distances up unchanged makes far leaves look close. Let them run `example-2`.
- **Treating a missing child as a leaf.** An empty side has no leaf, so it hands up an empty list. Let them run `two-nodes-left`.

## Prerequisites

- Recursion on a binary tree, and what a call returns to its parent.
- Breadth-first search, for the first approach.
