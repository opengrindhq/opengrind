## Pattern

A walk from the root to every leaf, carrying a value down that is built one step at a time.

## Key insight

The number for any path is its parent's number, times ten, plus the node's own digit. Carry that number down as you walk, and add it into the total only when you reach a leaf. Each node is visited once.

## Questions that lead there

1. Take the path 1, 2, 3. How do you get its number from the number of the path 1, 2?
2. When you reach a node that has children, should its number go into the total?
3. If each node held the number of its path, what would a leaf need to do?
4. How do you tell a leaf from a node with only one child?
5. Why would building each path as a separate string be slower than carrying the number?

## Traps

- **Reversing the digits.** Ask: "Which digit is the most significant in the path 1, 2?" Let them run `digit-order-trap`.
- **Treating a node with one child as a leaf.** Ask: "What does the node with only a right child have below it?" Let them run `right-only-trap`.
- **Adding at every node, not only at leaves.** Ask what a node in the middle of a path contributes to the total. Let them run `left-chain`.

## Prerequisites

- Binary trees: a node has a left child and a right child, each of which may be missing.
- A stack used to walk a tree without recursion.
