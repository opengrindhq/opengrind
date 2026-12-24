## Pattern

A bottom-up pass over a tree, children before parents. Each node measures the best path with itself on top, using both sides, and hands its parent only one side.

## Key insight

Every path has one highest node, the one closest to the root. Only there can it use both sides. Everywhere else it passes through, so it uses one side at most. So each node adds its two sides for the best, and hands up only the longer one. A side counts only if the child holds the same value.

## Questions that lead there

1. Show `question`. Which path of equal values is the longest here? Does it touch the root?
2. How would you find it with no cleverness at all? Show `every-pair`, then step through it.
3. Node C holds 4 like three other nodes. Why is its whole row 0?
4. How many pairs do 10,000 nodes make? What gets walked again and again?
5. Show `highest-node` up to the longest path. Which of its nodes is closest to the root?
6. Now show its highest node. How many sides does the path use at B? If it goes on up to A instead, how many can it keep?
7. If you knew how far equal values go down each side of a node, how long is the best path with that node on top?
8. What decides whether a side counts at all?
9. What should a node hand its parent: one side or both? Why?
10. In what order must the nodes be handled, so the children's numbers are ready? Show `hand-up`, then step through it.
11. C hands up 1, but A counts that side as 0. Why?

## Traps

- **Handing both sides up.** Ask: "When a path goes on to the parent, how many of this node's children can it have used?" Point at B in the hand-up picture, then let them run `example-2`.
- **A path that never bends.** Ask: "Can the best path go down both sides of one node?" Let them run `bend-at-middle`.
- **Forgetting the right side's value check.** Ask: "What if the right child holds a different value?" Let them run `no-match`.
- **Only looking at the root.** Ask: "Does the best path have to touch the root?" Let them run `bend-at-middle`.
- **Counting nodes instead of edges.** Ask how many edges join two nodes. Let them run `two-equal`.

## Prerequisites

- Binary trees, and walking one with recursion.
- A value a node works out from its children's values.
- Keeping a running best while a call returns something else.
