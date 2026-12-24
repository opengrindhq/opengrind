## Pattern

A post-order walk that rewrites a tree: both children are settled before their parent, and each call returns the parent's new child.

## Key insight

When a node is handled after its children, whatever still hangs from it has survived. So a deleted node can put those children in the answer and return nothing, and the parent cuts the link by storing that nothing.

## Questions that lead there

1. Show `question`. Which links break when the tinted node goes?
2. Which nodes become the top of a tree of their own? Is there one test that finds them all?
3. How can a node find out whether its parent was deleted? Show `tops`, then step through it.
4. That plan keeps a second copy of the tree and a note of every parent. What if we cut the tree we were given instead?
5. Suppose a deleted node hands over its two children. What must already be true of them?
6. So which is settled first, a node or its children? Show `settle`, then step through it.
7. What should a call return to the parent, for a survivor and for a deleted node?
8. What does the parent do with what comes back? Show `kept-link`, and ask what is missing.
9. Who puts the root's own tree in the answer?

## Traps

- **Losing the cut-off pieces.** Ask where 4 goes when its parent 2 is deleted. Let them run `trap-orphan-subtree`.
- **Keeping the dead link.** Ask what a survivor holds after its child is deleted. Let them run `trap-kept-link`.
- **Handing over children too early.** A deleted node's child may be deleted too. Let them run `example-4`.
- **Forgetting the root's own tree.** A surviving root has no parent to put it in the answer. Let them run `keep-single`.

## Prerequisites

- Recursion over a binary tree, using what each call returns.
- Hash sets, for checking whether a value is in the list.
