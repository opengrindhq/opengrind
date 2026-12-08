## Pattern

Walk the tree bottom-up. Each node reports one number to its parent, and also checks whether a path topped at that node can use both of its sides.

## Key insight

A path that goes up through a node can use only one side of it. A path topped at that node can use both sides. So each node reports its one-sided run upward and combines the two sides for the best answer.

## Questions that lead there

1. How long is the longest path that starts at one node and goes down? How long is one that goes down through a single child?
2. What decides whether a child can join the path? It must hold the same value as its parent.
3. If the best path has a top node, which of its nodes are on the left side, and which on the right?
4. Can a path that continues up past this node use both of its sides? Why not?
5. So what should each node pass up, and what should it compare against the best?

## Traps

- **Going down one side only.** Ask: "Can the best path bend at a node with two equal children?" Let them run `bend-at-middle`.
- **Forgetting the right side's value check.** Ask: "What if the right child holds a different value?" Let them run `no-match`.
- **Counting nodes instead of edges.** Ask how many edges join two nodes. Let them run `two-equal`.

## Prerequisites

- Binary trees and recursive traversal.
- Keeping a running best while a recursive call returns a value to its caller.
