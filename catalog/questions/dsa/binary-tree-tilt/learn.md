## Pattern

A walk that returns a value to its parent, and does a side job on the way back up.

## Key insight

A node's tilt depends on the whole totals of its two subtrees. Those totals come up from below for free, so the walk can compute each one once and use it at the parent.

## Questions that lead there

1. What do you need to know about the left side of one node to get that node's tilt?
2. Is the left side only its child's value, or the whole subtree under it?
3. If a call returns the total of its own subtree, what does its parent do with that number?
4. Which nodes get visited, and how many times is each one visited?
5. What should a missing child contribute?

## Traps

- **Using the child's value.** Ask: "Does the left side of the root hold only the node on the left?" Let them run `child-values-trap`.
- **Only the root.** Ask whether a node lower down has a tilt. Let them run `only-root-counts`.
- **Missing children.** Ask what a node with one child contributes on the empty side. Let them run `right-skew`.

## Prerequisites

- Recursion over a binary tree.
- Returning a value from a recursive call and using it in the parent.
