## Pattern

Depth-first search on a tree: write a node, then finish everything below each child before the next child starts. An explicit stack can hold what comes later.

## Key insight

Later children must wait until everything below the first child is written. Push the children last to first, so the first child is on top. Everything below it then goes on top of its siblings too, so they can't come out early.

## Questions that lead there

1. Show `question`. Which value does preorder write first, and which comes second?
2. After 3 is written, does 9 come next, or something below 3?
3. If each child could hand you its own finished list, how would you build the list for a node? Show `join-lists`, then step through it.
4. Look down one column of the grid. How many times is a deep value written?
5. What if every call writes into one shared list? Show `one-call-each`, then step through it.
6. What do the orange nodes have in common, and what remembers them for us?
7. Now there is no recursion. Of all the waiting nodes, which one do we need next: the one that has waited longest, or the newest?
8. Which structure gives back the last thing you put in? So which child goes in first? Show `stack-walk`, then step through it.
9. What comes out if the children go in first to last? Show `first-child-first`.
10. How many times does each node go on the stack? Which tree makes the stack grow the most?

## Traps

- **Pushing the children first to last.** Ask which child is on top after the pushes. Let them run `trap-sibling-order`.
- **Reading level by level.** Ask whether a child's own children come before its siblings. Let them run `trap-breadth-first`.
- **Writing the node after its children.** That is postorder. Ask where the root's value sits in the answer. Let them run `chain-of-four`.
- **Handling only two children.** Ask how many children a node can have here. Let them run `wide-root`.
- **Starting with a missing root on the stack.** Let them run `empty-tree`.

## Prerequisites

- Trees: root, children, siblings, and what lies below a node.
- Recursion over a tree, with a base case for an empty tree.
- Stacks: push, pop, and last in, first out.
