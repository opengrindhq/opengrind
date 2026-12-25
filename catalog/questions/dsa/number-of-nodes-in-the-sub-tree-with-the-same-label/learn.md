## Pattern

Bottom-up pass over a tree: finish the children first, then add what they found to their parent.

## Key insight

A node's letter counts are its children's counts added together, plus one for its own letter. A child must report every letter, because the nodes above it may carry a different one.

## Questions that lead there

1. Show `question`. Why is node 0's answer four? Which nodes did you look at?
2. How would you answer one node with no cleverness at all? Show `every-subtree`, then step through it.
3. Look down the last node's column in the grid. How many walks visited it, and why?
4. How many visits is that on a path of 100,000 nodes?
5. Show `parts-below` at its first stage. If node 0 may only ask its two children, what must it ask them?
6. Show the two parts. Node 1's own answer is two. Why is that no use to node 0?
7. Show the sum. How many numbers must each node keep, and why is that a fixed amount?
8. When is a node allowed to add its counts to its parent's? How could you get the nodes in such an order?
9. Show `fold`, then step through it. At node 1, why does its count of a matter?

## Traps

- **Only direct children.** Ask: "Does a subtree stop at the children, or does it go all the way down?" Let them run `chain-same-trap`.
- **Taking the first number of an edge as the parent.** Ask which end is nearer the root when an edge lists the child first. Let them run `child-first-trap`.
- **Passing up only the node's own letter.** Ask how the first node hears about an a that sits below a b. Let them run `alternating-path`.
- **Going by node number, not by the order of the walk.** Ask whether a parent always has the smaller number. Let them run `random-small`.
- **Searching every subtree again.** Right, but too slow on a long path. Let them run `large-path-same`.

## Prerequisites

- A tree as a graph: neighbour lists, and a parent for each node once a root is chosen.
- Walking a tree without recursion, with a stack of nodes still to visit.
- Counting letters with a list of 26 numbers.
