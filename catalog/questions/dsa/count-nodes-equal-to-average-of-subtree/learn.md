## Pattern

A post-order walk: settle both children first, and let each hand up two numbers about its whole subtree.

## Key insight

A subtree's sum is the node's value plus its children's sums. Its size is one plus their sizes. So two numbers from each child give the parent its average, and no node is read again.

## Questions that lead there

1. Show `question`. Which nodes are in the root's subtree? Which are in the right child's?
2. What does a leaf's average equal? Does a leaf always count?
3. How would you check one node with no cleverness at all? Show `each-subtree`, then step through it.
4. How many times was D read, and for which tops? What would a long chain cost?
5. While adding up A's subtree, which smaller totals did we pass and throw away?
6. What if each child handed up only its average? Show `average-only`, then step through it. Why does it go wrong at A and not at B?
7. So which two numbers should a child hand up?
8. Which goes first, a node or its children? Show `hand-up`, then step through it. Predict B, C and A before each step.
9. B does not match. Why does it still hand up its two numbers?
10. C has no left child. What should an empty side hand up?

## Traps

- **Averaging the averages.** Ask how many nodes each number stands for. Let them run `example-1`.
- **Not rounding down.** Ask what 5.5 becomes in this question. Let them run `round-trap`.
- **Counting an empty side as a node.** Ask how many nodes are in a tree of one. Let them run `single-node`.
- **Dividing by the node and its children only.** Ask how many values went into the sum. Let them run `all-equal-seven`.
- **Leaving the node itself out of what it hands up.** Ask what a leaf should tell its parent. Let them run `two-nodes`.

## Prerequisites

- Recursion over a binary tree, with a check for an empty node.
- Returning two values from a call and using both in the parent.
- Integer division, which rounds down when nothing is negative.
