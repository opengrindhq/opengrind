## Pattern

Rerooting on a tree: work out the best path below every node, then carry the best path above it down from parent to child.

## Key insight

The smallest path is always the root alone, so a root's spread is its heaviest path without the root's own price. That path starts by crossing one edge. So give every edge two numbers: the best path below it, and the best path above it. The answer is the largest of them all, and two passes over the tree fill them in.

## Questions that lead there

1. Show `question`. What is the spread of node 0? What would it be from node 3?
2. How would you find the best root with no cleverness? Show `every-root`, then step through it.
3. Look at the green cells. Why is the smallest sum always the root alone?
4. How many node visits is that for 100,000 nodes?
5. Show `one-edge` at its first stage. The root's price is in both sums. What is left when you subtract?
6. Now show the rest of `one-edge`. What does the same edge give you when you cross it the other way?
7. If you had both numbers for every edge, how would you read off the answer?
8. How does a node get its best path down from its children? Which nodes have to go first? Show `down-pass`, then step through it.
9. You step up from `c` to its parent `u`. Where can the path go next, and where can it not go?
10. What if the best child of `u` is `c` itself? Show `up-pass`, then step through it.

## Traps

- **Fixing node 0 as the root.** Ask whether node 0 is special in the question. Let them run `root-zero-trap`: it gives 9, not 11.
- **Going back into the same child.** Ask: "You just left a child. Can the path from its parent enter it again?" Keeping only one best child does this. Let them run `example-4`: it gives 26, not 17.
- **Losing the old best.** When a new best child arrives, the old one must move to second place. Let them run `example-4`: without that move it gives 16.
- **Counting the root's price.** Ask what the smallest path takes away. Let them run `two-nodes`: keeping the root's price gives 7, not 4.
- **Small integers.** Ask how large a sum of 100,000 prices can get. In a language with 32-bit integers, let them run `deep-path`.
- **Walking with recursion.** Ask how many nested calls a line of 100,000 nodes needs. Plain Python stops at about 1,000, so use a list.

## Prerequisites

- Trees as lists of neighbours, and what a root, a parent, a child and a subtree are.
- Working out a value for each node from its children.
