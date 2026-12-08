## Pattern

Walk the whole tree once and look at each node's two child slots.

## Key insight

Siblings always share a parent, so whether a node has a sibling is decided by its parent alone. A child is lonely exactly when the other child slot of its parent is empty. The root is never a child, so it is never reported.

## Questions that lead there

1. Which nodes are siblings of one another? Where would you look to find them?
2. For a node that is a child, what can you check about its parent alone?
3. If the parent's other slot is empty, what does that tell you about the child?
4. Do you need to search for each node's parent, or can you know it while you walk?
5. What does the same test say about the root?

## Traps

- **Only checking the left child.** Ask what happens when the lonely child sits on the right. Let them run `right-skew`.
- **Reporting only leaves.** Ask whether a lonely node can still have children of its own. Let them run `left-chain`.
- **Reporting the root.** Ask whether the root has a sibling. Let them run `two-nodes`.

## Prerequisites

- Binary trees and how level order input marks missing children.
- Walking a tree with a stack or a queue.
