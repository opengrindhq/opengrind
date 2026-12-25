## Pattern

Depth-first search with a stack, where each waiting node is paired with its copy.

## Key insight

A child's copy belongs under its parent's copy. If each node waits on the stack beside its own copy, that place is known the moment the node is popped, and nothing has to be searched for.

## Questions that lead there

1. Show `question`. What must be the same in the copy, and what must be different?
2. What if we make a new root and give it the original children? Show `keep-children`, then step through it.
3. Change the 9 in that result. What happens to the original tree, and why?
4. So every node needs a new node. How many new nodes is that here?
5. Say all the new nodes are made and kept in a list. How would you find the one that goes above the copy of 9? What does that cost for a big tree?
6. When you make the copy of 9, which node are you working on? What else would you want at hand?
7. So what should wait on the stack for each node? Show `pair-walk`, then step through it. Before each step, ask which pair is popped and what goes under its copy.
8. The walk pops 2 before 4 and 7. Why is 2' still the last child of 10'?
9. Two nodes hold the same value. Could they share one copy? Show `one-per-value`, then step through it.

## Traps

- **Keeping the original children.** Ask: "Is every node in your copy new, all the way down?" Let them run `chain-decreasing`.
- **Sharing one copy per value.** Ask what happens when two different nodes hold the same value. Let them run `trap-same-value`.
- **Adding a copy only when its pair is popped.** Ask which child is popped first. Let them run `sibling-order`.
- **Forgetting the empty tree.** Ask what the root's value is when there is no root. Let them run `no-nodes`.

## Prerequisites

- Trees made of nodes, each with a list of children.
- A stack: the last item added is the first to leave.
- The difference between a node and the value it holds.
