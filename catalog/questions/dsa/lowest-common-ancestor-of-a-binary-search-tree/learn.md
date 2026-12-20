## Pattern

Walk down a search tree from the root, letting the two target values pick the side, and stop where they no longer agree.

## Key insight

In a search tree, if both targets are smaller than a node, both lie in its left subtree, and if both are larger, both lie in its right subtree. Either way a lower common ancestor exists on that side. The first node where that stops being true, because the targets fall on different sides or one of them is the node, is the lowest common ancestor.

## Questions that lead there

1. Show `question`. Which nodes have both p and q in their subtree? Which of those is the deepest?
2. How would you answer with no cleverness at all? Show `every-candidate`, then step through it.
3. Why do the nodes that pass form one path from the root down? Why is the deepest of them the answer?
4. Look at the grey at each step. How much does each search look at, and how often are the same nodes searched again?
5. At the root, both targets are smaller than it. Without searching, which side must hold them? What does the other side hold?
6. If both targets are on the left, can the root be the lowest common ancestor? Where must the answer be?
7. Show `walk-down`, then step through it. At each step, which side is crossed out, and why can it never hold the answer?
8. At 40 the targets fall on different sides. Why can no node below 40 have both?
9. What if one target is the node itself, as in the third example? Where should the walk stop?
10. How many nodes does the walk visit at most? What is that on a balanced tree, and on a chain?

## Traps

- **Walking on when a target is the node itself.** Ask: "If the current node is p, which side holds p?" Let them run `ancestor-is-answer`.
- **Returning the node above.** Ask: "Is the node where the walk stops the node you return?" Let them run `answer-below-root`.
- **Going to one side when only one target is on it.** Ask what the other target's side means for the answer. Let them run `split-at-root`.

## Prerequisites

- Search trees: which side holds the smaller values.
- Ancestors and subtrees, and that a node counts as part of its own subtree.
- Trees stored in level order, with gaps for missing children.
