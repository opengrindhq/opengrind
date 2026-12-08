## Pattern

Walk a tree once and build its copy alongside it, one node at a time.

## Key insight

Every node of the copy must be new, and each new node must sit under the copy of its parent, in the same position. A copy that keeps an original child has not copied that child at all.

## Questions that lead there

1. What must be true of each node in the copy, compared with the original?
2. The root's copy needs children. Which nodes need copies, and how many are there?
3. Once you have made a copy of a child, where does it go?
4. After you handle one node, how do you find the next one to copy?
5. What would hold the nodes still to do, and in what order should you take them out?

## Traps

- **Keeping the original children.** Ask: "Is every node in your copy new, all the way down?" Let them run `chain-decreasing`.
- **Sharing one copy per value.** Ask what happens when two different nodes hold the same value. Let them run `trap-same-value`.

## Prerequisites

- Trees made of nodes, each with a list of children.
- Visiting every node without recursion, using a stack or a queue.
