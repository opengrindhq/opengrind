## Pattern

Find the first place where the paths from two nodes meet. Record where each node came from, then follow the paths up from one of them.

## Key insight

Every node has exactly one path up to the root. The two nodes' paths share the root, and they share everything above their lowest common point. The first node that is on both paths, climbing from one of them, is the answer.

## Questions that lead there

1. Which nodes are above a given node? What does "above" mean in a tree?
2. Can a node be above itself, for the purposes of this question?
3. If p is above q, which node is the answer? If p and q are in different branches, which node is it?
4. How could you record the way up from every node, so that you can climb from any node you like?
5. Once one path is marked, what does the first unmarked node on the other path tell you?

## Traps

- **Forgetting a node can be its own ancestor.** Ask: "If p is above q, what should the search return?" Let them run `ancestor-trap`.
- **Taking the left side first.** Ask what happens when the two nodes sit on opposite sides of a node. Let them run `left-first-trap`.
- **Using the order of the values.** Ask: "Does this tree keep smaller values on the left?" Let them run `not-a-search-tree`.

## Prerequisites

- Walking a binary tree from the root with a stack, visiting each node once.
- Comparing two references to decide whether they point at the same node.
