## Pattern

Postorder walk of a tree: write every node before its children, with a stack, then reverse the list.

## Key insight

Read a postorder backwards and each node comes before everything below it, with the children from right to left. In that order no node has to wait, so a simple walk with a stack can write it. One reverse at the end gives the answer.

## Questions that lead there

1. Show `question`. Which value must come last in the list? Which one comes first, and why?
2. When is any one node allowed to be written?
3. What would a recursive function do at a node, and in what order? How many calls are open at once in a tree of 1,000 levels?
4. Now without recursion. Show `read-backwards` up to the answer. Where is the parent in each coloured block?
5. Read that list from its end. Where is each parent now, and in what order do the root's children come? Show the last row.
6. In that order, does a node have to wait for the nodes below it?
7. We keep the nodes still to visit on a stack. Which child must be on top, and so in what order do you push them?
8. Show `stack-walk`, then step through it. When 2 is taken, where do its children go, compared with 8 and 9? What does that do to 8 and 9?
9. The stack is empty. What is left to do to the list?

## Traps

- **Stopping at two children.** Ask how many children a node here can have. Let them run `wide-root`.
- **Never reversing the list.** Ask where the root's value sits. Let them run `chain-of-six`.
- **Pushing the last child first.** Ask which child comes out first, and where it is after the reverse. Let them run `wide-root`.
- **Reading an empty tree's root.** Let them run `no-nodes`.

## Prerequisites

- Trees: nodes, children, leaves, and what a subtree is.
- Recursion on a tree.
- A stack: the last item added is the first one taken off.
