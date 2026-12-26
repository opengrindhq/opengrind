## Pattern

Walk a tree inorder without a stack, by keeping the way back up in the tree's own empty right links. This is the Morris traversal.

## Key insight

The last node recorded in a left subtree is its rightmost node, and its right link is empty. Point that link at the node above the subtree, and going right from there leads back up at just the right time. Remove the link on arrival, and the tree is as it was.

## Questions that lead there

1. Show `question`. Which value is recorded first? Which nodes did you pass on the way to it?
2. How would a recursive function do this? Show `calls-wait`, then step through it. What do the orange nodes have in common?
3. How much memory do those waiting calls take on one long chain? Why does that break the rule?
4. Show `free-link` up to the left side. Which of the blue nodes is recorded last, just before 5?
5. How do you find that node in any tree? What does its right link, the small box, hold? Now show its last node.
6. The walk goes right after recording a node. Where would you like that to lead from 4? Now show the link.
7. Show `links`, then step through it. What happens at a node with no left child? What happens the first time we meet a node with one?
8. When we meet a node with a left child, how can we tell whether its left side is done?
9. After the last step, what is left of the links we laid?
10. Finding the rightmost node takes a search. How many times is any one right link followed?

## Traps

- **Recording on the first visit.** Ask when a node's own value should come out, compared with its left side. Let them run `balanced-bst`.
- **Going left after a node with no left child.** Ask where the walk should go next. Let them run `right-chain`.
- **A search that never ends.** The search for the rightmost node must also stop at a link back to the current node. Let them run `two-nodes`.
- **Leaving a link in place.** No test catches this, because the list is still right. Ask what the tree looks like at the end.

## Prerequisites

- Binary trees: nodes, children, and what a subtree is.
- Inorder with recursion.
- Changing the links of a linked structure.
