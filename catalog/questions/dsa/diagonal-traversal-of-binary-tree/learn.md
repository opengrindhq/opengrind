## Pattern

Breadth-first search, where each node carries a number and goes into the bucket for that number.

## Key insight

A node's diagonal number comes from its parent: a right child keeps it, a left child gets one more. A walk that goes level by level, left to right, meets the nodes of each diagonal in the order the answer wants. So one walk fills every bucket, already in order.

## Questions that lead there

1. Show `question`. Which child keeps its parent's diagonal number, and which one gets one more?
2. Node 13 is in the right half of the tree. Why does it share a diagonal with 3?
3. Say you have a list of all the nodes with their numbers. What does it cost to read it once for each diagonal? Try a long chain of left children.
4. When you reach a node, you know its number. Where could you put its value straight away?
5. Inside a bucket, which node must come first? Which walk meets the nodes in that order?
6. Show `fill-buckets`, then step through it. When 7 is taken, where is 13, and why does that settle the tie?
7. At the last step, does any bucket need sorting?
8. What if the walk went depth first? Show `depth-first`, then step through it. Which node comes too late?
9. What happens if the two children swap their numbers? Show `swapped`, then step through it.

## Traps

- **Walking depth first.** Ask: "On diagonal 1, which should come first, 5 or 7? Which one does your walk meet first?" Let them run `preorder-trap`.
- **Following each line of right children to its end.** The numbers are right, but a deep node still gets in too early. Let them run `preorder-trap`.
- **Swapping the two sides.** Ask: "Which child keeps its parent's number?" Let them run `mirror-trap`.
- **Grouping by depth.** Ask: "Do two nodes at the same depth always share a diagonal?" Let them run `complete-seven`.

## Prerequisites

- Binary trees, and what the depth of a node is.
- A queue: the first one in is the first one out.
- A map from a key to a list.
