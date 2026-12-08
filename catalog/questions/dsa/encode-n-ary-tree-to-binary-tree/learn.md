## Pattern

Walk the tree level by level, and turn each node's group of children into two pointers.

## Key insight

Each node needs only two links in the binary tree: one to its first child and one to its next sibling. Every child is reached exactly once, so one pass over the groups links the whole tree.

## Questions that lead there

1. How many numbers does the list hold for a tree of N nodes?
2. Which child of a node must the binary tree reach first?
3. Once one child is placed, what can it point to for the next child?
4. Can a child need two parents? What would that mean for the list?
5. In what order can you read the groups, so a parent's children are known before you link them?

## Traps

- **Forgetting the sibling links.** Ask what happens to the second child. Let them run `three-children-root`.
- **Making the left pointer the last child.** Ask which child the left pointer should reach first. Let them run `three-children-root`.
- **Assuming the root is labelled 1.** Ask what the first number in the list is. Let them run `two-nodes`.
- **Miscounting the -1 markers.** Ask how many -1 markers there are in total. Let them run `mixed-leaves`.

## Prerequisites

- Level-order traversal of a tree.
- Binary tree left and right pointers.
