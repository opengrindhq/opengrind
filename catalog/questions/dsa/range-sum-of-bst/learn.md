## Pattern

Use the order of a sorted structure to decide which parts to visit, and skip the parts that cannot contain an answer.

## Key insight

In a binary search tree, everything in a node's left subtree is smaller than the node, and everything in its right subtree is larger. So a subtree that lies entirely outside the range can be skipped, but a node outside the range can still have children inside it.

## Questions that lead there

1. What does a full walk cost on a tree with 20,000 nodes?
2. Which values sit under a node whose value is below low?
3. Which values sit under a node whose value is above high?
4. If the left subtree of a node cannot reach the range, what does that save?
5. Can a node outside the range still have a child inside it? Which child?
6. What should a stack hold, and when should a child go onto it?

## Traps

- **Stopping at a node out of range.** Ask: "The node is out of range, but what is under it?" Let them run `trap-blocked-parent`.
- **Strict bounds.** Ask whether a value equal to low counts. Let them run `low-equals-high`.
- **Forgetting the upper bound.** Ask what happens to a value above high. Let them run `mid-range`.

## Prerequisites

- Binary trees and walking them with a stack.
- The search tree rule: smaller values to the left, larger to the right.
