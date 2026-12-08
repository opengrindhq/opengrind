## Pattern

Repair a tree from the bottom up, so each node is fixed once its subtrees are already correct.

## Key insight

A node's subtrees are heaps once every node below it has been fixed. So the work can start at the last node that has children and move toward the root. A single value sinks along one path to a leaf, and most values are near the bottom, so the total work is linear.

## Questions that lead there

1. Which indexes in the array have children, and which are leaves?
2. When you reach a node, what do you know about its two subtrees?
3. If the node's value is smaller than a child, what must you do with it?
4. After you swap the value down, can the value still be too small for its new children?
5. Why does going from the root down give a worse result than going from the bottom up?

## Traps

- **Skipping the root.** Ask: "Does index 0 have children? Does your loop reach it?" Let them run `root-too-small`.
- **Swapping once.** Ask: "After the swap, is the value you moved down still in the right place?" Let them run `cascade`.

## Prerequisites

- Index arithmetic for a complete binary tree stored in an array.
- What a heap property means: each parent is at least as large as its children.
- Swapping values in place.
