## Pattern

Tree rewriting, where each node's new value comes from its children.

## Key insight

Every total must read the children's original values. So nothing may be written until the totals for the parents that need those values are known, and the answer is then one preorder walk.

## Questions that lead there

1. If you change a child first, what does its parent read afterwards?
2. Which nodes are immediate children, and which are deeper?
3. What should a node with no children hold?
4. Can you compute every total before writing any value? What would you need to store?
5. Once the values are written, how do you list them in preorder?

## Traps

- **Writing values before the parent reads them.** Ask what a parent reads after its child has changed. Let them run `chain-three`.
- **Summing everything below a child.** Ask whether a grandchild is an immediate child. Let them run `grandchild-trap`.
- **Leaving leaves alone.** Ask what a node with nothing under it should hold. Let them run `two-nodes`.

## Prerequisites

- Binary trees, and reading a tree given in level order with null gaps.
- Walking a tree with an explicit stack, in preorder.
