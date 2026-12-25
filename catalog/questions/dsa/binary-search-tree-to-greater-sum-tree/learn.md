## Pattern

Reverse in-order traversal of a binary search tree, with one running total carried from node to node.

## Key insight

Going right, then to the node, then left meets the values from largest to smallest. So when a node is reached, the total already holds every larger value.

## Questions that lead there

1. Show `question`. Pick the node 3. Which numbers were added to it, and where in the tree are they?
2. How would you find those numbers with no cleverness at all? Show `check-all`, then step through it.
3. Why does it keep a list of the original values, and not read the tree again?
4. Which additions does it repeat from one node to the next?
5. If you could visit the nodes in any order, which order would let you reuse the last sum?
6. In a search tree, where are the values larger than a node, and where are the smaller ones?
7. So which side do you visit first, and when do you handle the node itself? Show `largest-first`, then step through it.
8. At node 3, nothing is on its right. How does the total already hold what it needs?
9. Which goes into the total, the original value or the one you just wrote?

## Traps

- **Walking left first.** Ask what the total holds when a node is reached in that order. Let them run `pair-left`.
- **Adding only the right subtree.** Ask whether larger values above a node count too. Let them run `balanced-seven`.
- **Writing the total before reading the value.** Ask what the node holds once it is overwritten. Let them run `right-chain`.

## Prerequisites

- Binary trees and recursive traversal.
- The difference between in-order, pre-order and post-order walks.
- Binary search tree ordering: smaller on the left, larger on the right.
