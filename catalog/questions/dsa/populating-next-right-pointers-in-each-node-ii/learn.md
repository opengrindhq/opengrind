## Pattern

Chain each depth in order, using the links the depth above has already set, with one pointer to start each depth.

## Key insight

Missing children mean a depth cannot be chained by pairing siblings alone. Walking the depth above through its next pointers visits the children in left-to-right order, so each child can be linked to the one before it, whatever the gaps.

## Questions that lead there

1. If a node has only a right child, which other node on its depth is next to it?
2. Two children of the same parent sit side by side. What about the last child of one parent and the first child of the next?
3. Once one depth is linked, how can you visit its nodes in order without keeping a list?
4. How do you find where the depth below starts?
5. Does a parent with no children change which pairs are next to each other?

## Traps

- **Linking only the children of the same parent.** Let them run `cousins`.
- **Starting the next depth from the first node's child only.** Ask what happens when that node is a leaf. Let them run `cousins`.
- **Assuming both children always exist.** Ask what the code does when a node has no left child. Let them run `gap-children`.

## Prerequisites

- Breadth-first traversal of a tree.
- Following next pointers through a linked structure.
