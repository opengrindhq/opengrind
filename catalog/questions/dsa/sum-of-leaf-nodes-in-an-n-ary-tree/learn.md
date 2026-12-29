## Pattern

Depth-first search with a stack, adding to one running total at the leaves.

## Key insight

A total doesn't depend on the order of its additions. So a leaf's value can be added the moment the walk reaches it, and nothing has to be passed back up the tree.

## Questions that lead there

1. Show `question`. Which nodes have no children? What do they add up to?
2. The root sees only its own children. How could it learn the values at the ends of the branches?
3. Suppose each node hands its parent a list of the leaf values below it. What does a leaf hand up, and what does a node with children do? Show `leaf-lists`, then step through it.
4. Look down the column of the first leaf. How many times was its value written, and why?
5. Make the tree a long chain with many leaves at the bottom. How much copying is that?
6. We need only the sum. Does the order of the additions matter? So when could a leaf's value be added?
7. Now nothing is passed up. How do we make sure we still reach every node? What must we remember while we follow one branch?
8. Show `add-on-the-way`, then step through it. Before each step, ask which node is popped, whether it has children, and what the total becomes.
9. Why can no leaf be added twice?

## Traps

- **Adding every node's value.** Ask which of the nodes are leaves, and whether the root is one of them. Let them run `small-star`.
- **Treating a node with one child as a leaf.** Ask what "no children" means for a node in the middle of a chain. Let them run `long-chain`.
- **Leaving the root out.** Some code looks only at children, so a lone root is never checked. Ask what the answer is when the root has no children. Let them run `example-3`.

## Prerequisites

- A tree's root, children and leaves.
- A stack: the last item added is the first to leave.
- Keeping a running total.
