## Pattern

One walk down the tree that carries the values of the two nodes above each node.

## Key insight

A triplet is named by its last node, and that node's parent and grandparent are known while walking down. So each node is checked once, with no search for its ancestors.

## Questions that lead there

1. How many triplets does one node finish? Can a node be the last node of more than one?
2. Which nodes have two ancestors at all?
3. Standing at a node, which values above it do you need?
4. How do you get those values for a child without searching back up the tree?
5. What do you add up, and what do you compare the sum with?

## Traps

- **Counting only leaves.** Ask: must a triplet end at a leaf? Let them run `chain-leaf-trap`.
- **Using at least instead of strictly above.** Ask what the rule says when the sum equals the threshold. Let them run `exact-threshold`.
- **Ignoring the grandparent.** Ask whether a parent and child pair has three nodes. Let them run `pair-sums-trap`.
- **Forgetting the depth limit.** Ask what a single node can form. Let them run `lone-negative`.

## Prerequisites

- Binary trees and level order input with null placeholders.
- Walking a tree with a stack or with recursion.
