## Pattern

Answer each subtree from its children first, then decide the node in one check.

## Key insight

A subtree is univalue when both children are univalue and each child matches the node. The children's answers are all the node needs, so one pass from the bottom up counts everything.

## Questions that lead there

1. To know whether a subtree is univalue, which parts of it do you need to look at?
2. Can you answer for a node without first answering for its children?
3. Once both children are settled, what does the node still need to check?
4. What should a call hand back to its parent, so the parent can decide?

## Traps

- **Skipping a node that has one child.** A node with one matching child is still univalue. Let them run `lone-child`.
- **Checking only one level down.** The child can match while a grandchild differs. Let them run `grandchild-differs`.
- **Forgetting a leaf counts.** A single node is a subtree of its own. Let them run `single-negative`.

## Prerequisites

- Recursion over a binary tree, with a null check at each call.
- Returning a value from a recursive call and using it in the caller.
