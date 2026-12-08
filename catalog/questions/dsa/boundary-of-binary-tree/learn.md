## Pattern

Reading the outline of a shape in parts, where each part follows its own rule.

## Key insight

The leaves form the bottom of the outline, and one walk finds them. The two sides are short chains of nodes that are not leaves, and each chain ends at a leaf. The right side is read from the bottom up, so its nodes are collected top down and then reversed.

## Questions that lead there

1. Which nodes are on the outline but are not leaves?
2. Why must a leaf never appear in a side, and why must the root never count as a leaf?
3. In what order does the right side appear in the answer, and why?
4. What is the answer for a tree with a single node?

## Traps

- **Counting a lone root twice.** Ask what the leaves are when the root has no children. Let them run `lone-node`.
- **Forgetting to reverse the right side.** Ask which node of the right side is nearest the leaves. Let them run `right-chain-three`.
- **Left side stopping early.** Ask what a node on the left side does when it has no left child. Let them run `zigzag-left`.

## Prerequisites

- Walking a tree in a fixed order, from left to right.
- Telling a leaf from a node with children.
