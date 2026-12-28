## Pattern

Rerooting on a tree: one pass collects values from the children, and a second pass hands the parent's side back down.

## Key insight

From any start, a path first goes down to a child or up to the parent. The slowest mark below comes from the children. The slowest mark up and out comes from the parent, leaving out the child the path came from. The answer is the larger of the two.

## Questions that lead there

1. Show `question`. Start at node 0. When is each node marked, and which comes last?
2. What does it cost to step into an odd node? An even one? Does it matter which side you come from?
3. How would you find every answer with no cleverness? Show `every-start`, then step through it.
4. How many node visits is that for 100,000 nodes?
5. Look at the last step. What did the walks from nodes 0, 1 and 2 have in common with the walk from node 3?
6. Hang the tree from node 0. In which two directions can a path leave a node?
7. If you know the slowest mark below each child, how do you get it for the parent? Show `slowest-below`, then step through it.
8. Now go up from a child to its parent. What are the two ways on from there?
9. Which part of the tree must you leave out, and why? Show `slowest-above`, then step through it.
10. What if the child you came from is the parent's slowest one? What else must you have kept?
11. How do the two values give the answer? Show `both-ways`, then step through it.

## Traps

- **Going back into the child you came from.** Ask: "You just went up from node 1 to node 0. Can the path go back into node 1?" Let them run `example-3`.
- **Reading odd or even from the depth.** Ask whether the rule is about a node's number or its level. Let them run `centre-two-star`.
- **Charging for the node you leave.** Ask which node's rule decides how long a step takes. Let them run `example-1`.
- **Walking with recursion.** Ask how many nested calls a path of 100,000 nodes needs. It may pass here, because this app allows very deep calls. Plain Python stops at about 1,000.

## Prerequisites

- Trees as lists of neighbours, and what a root, a parent and a child are.
- Walking a tree outward from one node.
