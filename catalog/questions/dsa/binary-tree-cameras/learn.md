## Pattern

Dynamic programming on a tree: settle the children first, and have each node pass one small state up to its parent.

## Key insight

Once a node's children are settled and it is still not watched, the best camera for it is on its parent. That camera watches everything a lower one could still help, and maybe more. So a node takes a camera only when a child needs it, and it reports 0 (not watched yet), 1 (has a camera) or 2 (watched by a child's camera). The root has no parent, so it is checked at the end.

## Questions that lead there

1. Show `question`. Which nodes does a camera on B watch? Which are left?
2. How would you find the fewest with no cleverness at all? Show `every-set`, then step through it.
3. Why does trying the smaller sets first matter? What happens to the number of sets in a tree of 1,000 nodes?
4. Take a leaf. Where could a camera sit so that the leaf is watched? Show `parent-first`, one side at a time.
5. Is there anything the leaf's camera watches that its parent's doesn't? So who should take the camera?
6. What does a parent need to hear from each child before it can decide?
7. Show `settle`, then step through it. Stop before E and C, and ask what each will do.
8. At C, one child has a camera and the other is not watched. Which matters first?
9. What happens at the root, which has no parent?
10. Could a cleverer plan use fewer cameras? Show `no-overlap`, one group at a time.
11. What if a leaf said it was watched? Show `leaves-watched`, then step through it.

## Traps

- **Treating leaves as watched.** Ask who watches a leaf when its parent has no camera. Let them run `leaf-trap`.
- **Forgetting the root.** Ask who takes a camera for a node with no parent. Let them run `single-node`.
- **Treating a missing child as not watched.** Every leaf then takes a camera. Let them run `example-1`.
- **Looking for a child's camera first.** A node can have one child with a camera and one that still needs help. Let them run `example-4`.
- **Forgetting that a camera watches its parent.** Ask how many nodes a camera in the middle of a chain watches. Let them run `left-three`.

## Prerequisites

- Recursion on a binary tree, with a missing child as the base case.
- Visiting both children before their parent (postorder).
