## Pattern

A post-order walk: each call returns one number to its parent, and adds a different number to a shared total on the way.

## Key insight

A node's tilt needs only the sum of each child's subtree. Each child can hand that sum up as it returns, so no value is added twice.

## Questions that lead there

1. Show `question`. What is on the left of the root: only node 2, or more?
2. What is the root's tilt? What are the tilts of the nodes below it?
3. How would you get every tilt with no cleverness at all? Show `both-sides`, then step through it.
4. Which nodes were added up more than once? What would a long chain cost?
5. While adding up the root's left side, which smaller sums did we pass and throw away?
6. If each child handed you the sum of its subtree, what else would you need to work out your own tilt?
7. So which goes first, a node or its children? Show `hand-up`, then step through it.
8. What does each call return, and what does it add to the total? Why are they different numbers?
9. What should a missing child return?

## Traps

- **Comparing the child values.** Ask: "Does the left side of the root hold only one node?" Let them run `child-values-trap`.
- **Only the root.** Ask whether a node lower down has a tilt. Let them run `only-root-counts`.
- **Returning the tilt.** Ask what the parent needs from the call: the gap, or the sum? Let them run `only-root-counts`.
- **Leaving the node itself out of the sum it returns.** Ask what a leaf should hand up. Let them run `example-1`.
- **Skipping a node with one child.** Ask what the empty side counts as. Let them run `right-skew`.

## Prerequisites

- Recursion over a binary tree.
- Returning a value from a recursive call and using it in the parent.
