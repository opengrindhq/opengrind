## Pattern

A post-order walk: each call sets its node from what its two children return, and returns a different number to its parent.

## Key insight

A node needs only the total of each side. Each child can hand up its subtree's total as it returns, so no value is added twice.

## Questions that lead there

1. Show `question`. What is on the left of the root: only node 2, or more?
2. What does the root become? What does node 2 become, and what does a leaf become?
3. How would you get every new value with no cleverness at all? Show `both-sides`, then step through it.
4. Why does that method go from the top down? What would node 2 read if its children had changed before it?
5. Which nodes were added up more than once? What would a long chain cost?
6. Could a node add just its two children's values? Show `children-only`, then step through it. Which nodes are missed, and why are nodes 2 and 3 still right?
7. While adding up the root's left side, which smaller totals did we pass and throw away?
8. If each child handed you the total of its subtree, what else would you need to set your own value?
9. So which goes before the other, a node or its children? Show `hand-up`, then step through it.
10. What does a node become, and what does it hand up? Why are they different numbers?
11. What should a missing child return?

## Traps

- **Stopping at the children.** Ask: "Does the left side of the root hold only one node?" Let them run `trap-direct-children`.
- **Ignoring the right side.** Ask: "What does a node with a right child and no left child become?" Let them run `right-only-child`.
- **Returning the new value.** Ask what a leaf should hand up: what it becomes, or what it held? Let them run `example-1`.
- **Losing the original value.** Ask what is left to read once the node has been overwritten. Let them run `left-chain`.
- **Leaving a leaf as it was.** Ask what both its sides add up to. Let them run `single-root`.

## Prerequisites

- Recursion over a binary tree, with the empty node as the base case.
- Returning a value from a recursive call and using it in the parent.
