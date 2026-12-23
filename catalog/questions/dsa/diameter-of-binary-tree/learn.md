## Pattern

A post-order walk over a tree, children before parents. Each node adds its two sides to update a running best, and hands its parent only its height.

## Key insight

Every path has one highest node, and the longest path there is the left height plus the right height. A child's height is what its parent needs anyway, so one walk checks every node.

## Questions that lead there

1. Show `question`. Which path has the most edges? Does it touch the root?
2. Show `highest-node` up to the longest path. Which of its nodes is closest to the root?
3. Now show its highest node. If you knew the height of each side, how long is the longest path with that node on top?
4. A side with two nodes on its longest way down: how many edges is that from the node above it?
5. How would you use this to find the answer with no cleverness? Show `measured-again`, then step through it.
6. Look at the last column of the table. Why is node 90 walked three times? What happens in a long chain?
7. What could a node hand its parent, so nobody walks below it again?
8. In what order must the nodes finish? Show `heights-up`, then step through it.
9. Node 50 has a bend of 4. Why does it hand up 3 and not 4?
10. The root's bend is 3. Why is the answer 4?

## Traps

- **Measuring only the root.** Ask: "Does the longest path have to touch the root?" Let them run `bend-below-root`, then `off-root-trap`.
- **Taking the deepest leaf.** Ask whether a path can climb first and then go down. Let them run `bend-below-root`.
- **Handing up the bend.** Ask: "When a path goes on to the parent, how many sides of this node can it use?" Point at node 50 in the heights-up picture. Then let them run `bend-below-root`: it gives 5, not 4.
- **Counting nodes instead of edges.** Let them run `single-node` and see that one node gives 0.

## Prerequisites

- Recursion over a binary tree.
- The height of a tree, worked out from the heights of its two sides.
- Keeping a running best during a walk.
