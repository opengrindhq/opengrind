## Pattern

Morris traversal: walk a tree without a stack, by borrowing its own empty right links as the way back up.

## Key insight

The last node on the right edge of a left subtree has an empty right link. Point it back at the parent, and the walk climbs up exactly when that subtree is done. Preorder records a node the first time it is reached, so the second visit only cuts the link.

## Questions that lead there

1. Show `question`. Which value comes first in preorder? Which value comes last?
2. How would you write it with recursion? Show `open-calls`, then step through it. What are the orange calls waiting for?
3. How much memory do those calls take in a long chain? What does the question allow?
4. Show `way-back` with only the left side in blue. After every blue node is recorded, where must the walk go? Is there a link that leads there?
5. Go right from node 2 as far as you can. Show the last node. What is free on that node?
6. Where should that link point? Show the link back. When will the walk follow it?
7. A node with a left child is reached twice. On which visit should preorder record it?
8. How can the walk tell the second visit from the first? Show `link-walk`, then step through it.
9. On step 7, node 4 has just been finished. Why does going right from it lead up?
10. What does the tree look like at the end, and why does that matter?

## Traps

- **Recording on the second visit.** Ask which value a preorder list starts with. Let them run `balanced-bst`.
- **Recording on both visits.** Ask how many times the walk reaches a node that has a left child. Let them run `two-nodes`.
- **Searching right without checking for the current node.** Ask what the search meets on the second visit. It goes round and never ends. Let them run `left-chain`.

## Prerequisites

- Binary trees and the three depth-first orders.
- Recursion on a tree, and the space its open calls take.
- Changing a link in a linked structure.
