## Pattern

A breadth-first search over a tree, one level at a time. Each node's answer comes from its level's total with its own group taken out.

## Key insight

A level holds only a node's cousins and its own siblings, the node included. So the level's total minus the siblings' total is the new number. Both totals must be noted before anything on that level changes.

## Questions that lead there

1. Show `question`. The green node ends up with 8. Where does that come from?
2. Which nodes on the green node's level would never count for it?
3. How would you find each node's cousins with no cleverness at all? Show `scan-each-node`, then step through it.
4. What does the step for node 5 repeat from the step for node 2?
5. Suppose you knew the total of a whole level. What would you take away to get one node's answer?
6. Whose children are those? How quickly can you read their total?
7. Show `take-out-siblings`, then step through it. What is noted before the first write on a level?
8. What is the root's new number, and why does no group ever write it?
9. What if a group's total is added up again before each write? Show `read-too-late`, then step through it.

## Traps

- **Counting a sibling as a cousin.** Ask: "Do 4 and 5 have different parents?" Let them run `sibling-trap`.
- **Adding up a group after one of its nodes has changed.** Ask: "What does the first child hold when the second one adds up the group?" Let them run `in-place-trap`.
- **Leaving the root as it was.** Ask: "Who else is on the root's level?" Let them run `single-node`.
- **Subtracting from the wrong level.** Ask: "Is that the total of the parents, or of the children you are writing?" Let them run `two-nodes`.

## Prerequisites

- Walking a binary tree with a list or a queue of nodes.
- Why a number must be read before it is replaced.
