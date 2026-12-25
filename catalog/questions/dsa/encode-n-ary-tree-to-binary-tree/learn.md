## Pattern

Left-child right-sibling: any tree fits in a binary tree when siblings link to each other. The list is read with a queue of parents.

## Key insight

A parent needs a link to its first child only. Each child can hold the link to the next one, so two links a node reach the whole tree.

## Questions that lead there

1. Show `question`. After the root, whose children does the first group list? And the second group?
2. How many -1 markers does a tree of N nodes have?
3. Show `two-links` at its first stage. How many children does the root have, and how many links does a binary node have?
4. If the root points at only one child, which one should it be? Show the next stage. Which nodes are cut off?
5. Which nodes still have a link free? What could they use it for? Show the last two stages.
6. Now read the list. When a group is read, how do you know which parent it belongs to?
7. Where should the children you just read wait, so their own groups come at the right time? Show `group-by-group`, then step through it.
8. What do you do when a group is only -1?
9. How many links lead to each node at the end?

## Traps

- **Forgetting the sibling links.** Ask how anyone could reach the second child. Let them run `three-children-root`.
- **Linking the parent to its last child.** Ask how anyone could reach the first child now. Let them run `three-children-root`.
- **Assuming the root is labelled 1.** Ask what the first number in the list is. Let them run `two-nodes`.
- **Not stepping past the -1 of an empty group.** Ask which parent the next group belongs to. Let them run `many-children-middle`.

## Prerequisites

- Level-order traversal of a tree.
- Binary tree nodes with a left and a right link.
