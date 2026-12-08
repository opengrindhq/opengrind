## Pattern

Walking a tree in order while rewiring its pointers as you go.

## Key insight

Once a node's left subtree is finished, its left pointer is free to reuse. Save the right child first, because the right pointer is about to be reused for the next node in the list.

## Questions that lead there

1. Which node in the list comes first? Follow the statement's order, not the root.
2. Once a node's left subtree is done, what can you do with its left pointer?
3. What must you remember when you reach a node, and why?
4. If you cut a node's right pointer before walking on, which nodes can you still reach?
5. What does an explicit stack let you do without recursion?

## Traps

- **Returning the root.** Ask where the list starts when the root has a left subtree. Let them run `left-chain`.
- **Clearing the right pointer too early.** Ask what is still reachable after the cut. Let them run `right-pair`.
- **Dereferencing an empty tree.** Ask what the code does when the root is null. Let them run `empty-tree`.

## Prerequisites

- Binary trees and their depth-first walks.
- Singly and doubly linked lists.
- Using a stack to replace recursion.
