## Pattern

A bottom-up rewrite of a tree: each node decides what its children become before it decides about itself.

## Key insight

A node is deleted or kept only after its two children have been settled. A kept node keeps only the children that survived. A deleted node hands each surviving child to the answer as the root of a tree.

## Questions that lead there

1. When a node is deleted, what happens to the subtree under it?
2. To decide what a node should keep, what must you already know about its children?
3. How does a deleted node pass its children on, and where do they end up?
4. What happens to the root of the whole tree if it is deleted?
5. If a kept node has a deleted child, what must it do with the link to that child?

## Traps

- **Losing the orphans.** Ask where the subtree under a deleted node goes. Let them run `trap-orphan-subtree`.
- **Keeping the dead link.** Ask what a kept node should point at after its child is deleted. Let them run `trap-kept-link`.

## Prerequisites

- Recursion over a binary tree, returning a value from each call.
- Sets, for checking whether a value is in the list to delete.
