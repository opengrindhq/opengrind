## Pattern

One walk over a tree, children before parents, also called post-order. Each node tries itself as the highest node of a path, using both sides, and hands its parent only one side.

## Key insight

Every path between two leaves has one highest node, and only there does it use both children. So the largest path with a node on top is its value plus the largest sum down each side. Each node can work out its own sum from what its children hand up.

## Questions that lead there

1. Show `question`. Which path between two leaves has the largest total? Which leaves does it join?
2. How would you find it with no cleverness at all? Show `every-pair`, then step through it. Which nodes are added more than once?
3. Show `highest-node` up to the green path. Which node on it is highest up? Must that node always be the root?
4. Now show the highest node. How many children does the path use there? And at node 7, which it only passes through?
5. If you fix the highest node, what do you need to know about its left side? And its right? Does one choice affect the other?
6. What should a node hand its parent: one side or both? Why?
7. Show `one-walk`, then step through it. What does a leaf hand up? What does a node with one child do to the best total?
8. Why can't a path have been missed?
9. What should the answer be when the tree has only one leaf?

## Traps

- **Only paths through the root.** Ask: "Does the best path have to reach the root?" Let them run `answer-avoids-root`, then show only-the-root and step through it.
- **Starting the best at zero.** Ask: "What is the answer when there is no second leaf?" Let them run `one-leaf-chain`, then show no-second-leaf.
- **Handing up both sides.** Ask: "When a path goes on to the parent, how many of this node's children can it have used?" Let them run `example-3`, which gives 27, not 26.
- **Scoring a node with one child.** Ask: "Does a path that stops at a node with one child end at a leaf?" Let them run `example-2`, which must give −1.

## Prerequisites

- Recursion over a binary tree.
- Taking the larger of the values two calls return.
- What a leaf is, and a node's height.
