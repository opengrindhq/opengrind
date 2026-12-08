## Pattern

Visit the tree in an order that meets the values one way, and carry a running total along.

## Key insight

In a binary search tree, the right subtree always holds the larger values. A walk that goes right first, then the node, then left, meets the values from largest to smallest. So a single running total already holds every larger value when the node is reached.

## Questions that lead there

1. To change one node, which other nodes do you need to look at?
2. If you could visit the nodes in any order, which order would make the answer for each node already known when you reach it?
3. In a binary search tree, where are the larger values, to the left or to the right of a node?
4. So what does a walk that goes right first, then the node, then left, give you at each node?
5. Which value should go into the total: the original one, or the one you just wrote into the node?

## Traps

- **Walking left first.** Ask what the total holds when a node is reached in that order. Let them run `pair-left`.
- **Only adding the right subtree.** Ask whether the larger values above a node count too. Let them run `balanced-seven`.
- **Setting the node before reading its value.** Ask what the node holds once it is overwritten. Let them run `right-chain`, where every node gets a total from the nodes after it.

## Prerequisites

- Binary trees and recursive traversal.
- The difference between in-order, pre-order and post-order walks.
- Binary search tree ordering: left is smaller, right is larger.
