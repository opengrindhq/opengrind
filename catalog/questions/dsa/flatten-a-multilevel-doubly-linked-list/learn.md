## Pattern

Splice-in: a tree-shaped structure is turned into a single line by hanging each child list in place, one node at a time.

## Key insight

A child list is a whole list of the same kind, so it can be flattened on its own first. Then it only has to be spliced between a node and the node after it, which means re-linking four pointers and keeping a reference to the node that followed.

## Questions that lead there

1. In the output, where does a child list sit relative to its parent node?
2. What is the first thing you must save before changing a node's next pointer?
3. If a child list is itself nested, does the same step still work for it?
4. After you splice a child list in, which pointers have changed, and which must be fixed?
5. What does an empty child list do to the steps above?

## Traps

- **Losing the rest of the level.** Ask what happened to the nodes that came after the parent. Let them run `trap-middle-child`.
- **Stale prev pointers.** Ask which node should point back at the node before it after the splice. Let them run `trap-prev-links`.

## Prerequisites

- Doubly linked lists, and what a prev pointer means.
- Recursion over a structure, and returning a value from a call.
