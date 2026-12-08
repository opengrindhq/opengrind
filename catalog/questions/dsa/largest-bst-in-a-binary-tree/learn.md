## Pattern

Pass facts up from the children: whether each subtree is valid, its size, and its range of values.

## Key insight

A subtree is a search tree only if every value on its left is below its node and every value on its right is above. Checking the immediate children is not enough. Each subtree can instead report its smallest and largest value. The parent then needs only its two children's reports to decide, and the same reports give the size of every valid subtree in one pass.

## Questions that lead there

1. For one node to be valid, which values does it need to compare with, and how far down?
2. What do you need to know about a left subtree to check its values against a node?
3. If a child is valid, what two numbers from it would help the parent decide?
4. What is the size of a valid subtree in terms of its children?
5. In what order must the nodes be processed so each one's children are already known?

## Traps

- **Checking only the children.** Ask whether a deep value on the left can be bigger than the node. Let them run `local-trap`.
- **Equal values.** Ask whether a value equal to the node may sit on either side. Let them run `equal-values`.

## Prerequisites

- Binary trees, and traversal in an order where children come before parents.
- Search trees and the in-order walk.
