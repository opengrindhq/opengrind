## Pattern

Walk down a binary tree by one choice at each node, and drop the side that can't hold the answer.

## Key insight

Every node is a leaf or has a leaf somewhere below it. So a left side that isn't empty always holds the leftmost leaf, and the walk never has to turn back.

## Questions that lead there

1. Show `question`. Which nodes are leaves? Is 3 one, with its left child missing?
2. The leaf 9 is closer to the root than 7. Why does 7 come first?
3. How would you find the answer if you were happy to visit the whole tree? Show `every-leaf`, then step through it.
4. After which visit did you already know the answer?
5. A stack gives back the node put on last. To visit the left side first, which child do you push first?
6. Show `stack-walk`, then step through it. When the walk stops, which nodes are still waiting?
7. Can a side that has at least one node have no leaf in it?
8. So will the walk ever come back for a waiting node? Do you need to keep them?
9. At a node with a left child, where do you go? And at a node with only a right child? Show `walk-down`, then step through it.
10. How many steps does this take on a tree that is one long chain?

## Traps

- **Stopping when there is no left child.** Ask: "Its left child is missing. Is it a leaf?" Let them run `right-only-trap`.
- **Returning the leaf closest to the root.** Ask: "Which side do you have to finish first?" Let them run `shallow-leaf-trap`.
- **Pushing the left child before the right one.** Ask: "Which child is on top now?" Let them run `sibling-leaf`.

## Prerequisites

- Binary trees: root, left child, right child, leaf.
- A stack, where the item put on last is taken first.
