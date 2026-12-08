## Pattern

Walk two trees of the same shape in step. A node's place in one tree tells you its partner in the other.

## Key insight

The clone has the same shape, so every node of the original has one partner in the clone, at the same spot. Follow the same route through both trees, and the partner of the target is waiting when you reach it.

## Questions that lead there

1. If you could only compare values, how would you find the target in the clone? What breaks if values repeat?
2. Is there a way to use the shape alone, without comparing values at all?
3. If you walk the original from the root and the clone the same way, what do you know when you reach the target?
4. How do you visit every node once, and what do you do when one side of a pair is missing?
5. What do you return, and which tree does it have to belong to?

## Traps

- **Walking only the left branch.** Ask what happens to the right child when a left child exists. Let them run `trap-left-first`.
- **Returning the original node.** Ask which tree the answer has to belong to. Let them run `root-target`.
- **Missing children.** Ask what the pair does when one side has no child. Let them run `inner-node-two-kids`.

## Prerequisites

- Binary trees, and walking them depth first with a stack.
- The level-order form of a tree, where a missing child is a gap in the list.
