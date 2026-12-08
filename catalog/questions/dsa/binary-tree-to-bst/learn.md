## Pattern

Keep a structure fixed, then reassign values so that a rule holds. Walk the structure in a fixed order, arrange the values, and put them back in that order.

## Key insight

In a binary search tree, the left-to-right order of the nodes is the order of their values. So when the shape must stay, the only freedom is which value goes to which position in that order. Sorted values placed in that order always work.

## Questions that lead there

1. Which can you change here, the nodes or their values?
2. If you walk the tree and write down the values you see, what order do they come out in?
3. In a search tree, what do you know about the left-to-right order of the values?
4. So which values should sit in those positions, and in what order?
5. Can you find those values first, then put them back?

## Traps

- **Assigning in level order.** Ask which node the smallest value should land on. Let them run `bfs-trap`.
- **Assigning in preorder.** Ask which values must sit in the left subtree of the root. Let them run `preorder-trap`.
- **Changing the shape.** Ask whether the shape is allowed to change. Let them run `left-chain`.

## Prerequisites

- Binary tree traversal in each order: left, root, right.
- Sorting a list.
- The rule for a binary search tree.
