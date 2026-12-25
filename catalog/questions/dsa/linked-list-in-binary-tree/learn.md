## Pattern

Depth-first search from each node of a tree, with a list that moves on one value per level.

## Key insight

The list may start at any node, so each node gets a try. From one start, a match moves the list on and asks both children. When a side fails, the search comes back to the same list value and tries the other side. A node and a list value fix the start, so no comparison happens twice.

## Questions that lead there

1. Show `question`. Where in the tree could the first list value sit?
2. Suppose I tell you the start. How do you check the list from there?
3. Show `starts` and step through it. Why is 7 out after one comparison, while its children still get a try?
4. At start 3 the left child fails. Why isn't the start out yet?
5. Show `dead-end` up to the left 6. It matches. Can we be sure this is the way?
6. Step on. When the search comes back up to 5, which list value is needed now?
7. What must a call do when the list is used up? What if the place is empty too?
8. Could the same node be compared with the same list value twice? Show `pairs`, then step through it.
9. So how many comparisons can there be for `n` tree nodes and `m` list values?

## Traps

- **Only the root.** Ask where the statement says the path must begin. Let them run `start-below-root`.
- **Committing to one child.** Ask what happens when the child that matches leads nowhere. Let them run `dead-end-below-root`.
- **Checking for an empty place first.** The list can end on a node with no children. Ask what the next call gets, then let them run `root-to-leaf`.
- **Calling a part of the list a match.** Ask what is left of the list when the tree runs out. Let them run `left-branch-dead-end`.
- **Skipping a level.** This comes from one recursion that both looks for a start and matches. After a match, the next value must be on a child, not anywhere below. Let them run `skipped-level`.

## Prerequisites

- Recursion over a binary tree.
- Walking a linked list node by node.
