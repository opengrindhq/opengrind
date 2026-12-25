## Pattern

A breadth-first search over a tree, one level at a time, keeping each node's parent. A level is all the nodes at one depth.

## Key insight

The target's level holds only the target, its sibling and its cousins. The target and its sibling have the target's parent, and no other node does. So keeping every node with another parent leaves exactly the cousins.

## Questions that lead there

1. Show `question`. Which nodes are at the target's depth, and which of them are its cousins?
2. How would you find one node's depth and parent with no cleverness at all? What does doing that for every node repeat?
3. If you hold all the nodes at one depth, how do you get all the nodes one deeper?
4. Can that miss a node? What do you know about a node at the moment you collect it?
5. Show `find-level`, then step through it. Why can the walk stop at the target's level?
6. What three kinds of node are on that level? What one fact tells the cousins from the rest?
7. Show `check-parents`, then step through it. Why does the target need no rule of its own?
8. What if nobody notes the parents? Show `depth-only`, then step through it.
9. What if you keep nodes only after you meet the target? Show `right-side-only`, then step through it.
10. In what order were the values kept? Is that the order to return?

## Traps

- **Counting a sibling as a cousin.** Ask: "Do 4 and 5 have different parents?" Let them run `sibling-trap`.
- **Looking only to the right of the target.** Ask: "What happened to the nodes you passed before you met the target?" Let them run `left-cousins-trap`.
- **Returning the values in left-to-right order.** Ask: "Must the smaller value be on the left?" Let them run `unsorted-values`.

## Prerequisites

- Walking a binary tree with a list of nodes.
- Sorting a list.
