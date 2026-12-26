## Pattern

A depth-first traversal that hands values down. Each node's answer depends on the two nodes above it, so the walk brings their values along.

## Key insight

A triplet is named by its last node, so each node ends at most one triplet. A node hands its children two values, its parent's and its own. Those are the children's grandparent and parent, so nobody searches for them.

## Questions that lead there

1. Show `question`. Point at the 4 in the bottom row. Which two nodes make a triplet with it?
2. How many triplets can end at one node? Which nodes end none?
3. A node doesn't know its parent. How would you find it with no cleverness at all? What does that cost on a chain of 100,000 nodes?
4. Going down from the root, you already passed those nodes. What should a node tell its children, so that they never search?
5. If a node was handed a grandparent and a parent, which value do its children no longer need?
6. Show `carry`, then step through it. At the 4, the sum is greater than x. Why isn't it counted?
7. At the 2, the sum equals x. What does the rule say?
8. Why is no triplet missed, and none counted twice?
9. Is a parent and its child enough? Show `pairs`, then step through it to the pair that sums to 7. What does that pair lack?
10. Must a triplet end at a node with no children? Show `leaves-only`, then step through it to the 3.

## Traps

- **Adding only two nodes.** Ask what the pair 3 and 4 is missing. Let them run `pair-sums-trap`.
- **Asking only the leaves.** Ask whether a triplet can end at a node with children. Let them run `chain-leaf-trap`.
- **Counting a sum that equals x.** Ask what "strictly greater" says about a tie. Let them run `exact-threshold`.
- **Leaving out the depth check.** Ask what sum a single node gives when missing nodes count as 0. Let them run `lone-negative`.

## Prerequisites

- Walking a binary tree with a stack or recursion.
- Passing a value from a parent to its children.
