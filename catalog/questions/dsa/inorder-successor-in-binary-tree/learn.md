## Pattern

Walk the tree in order with a stack, and use one flag to stop a node after the target.

## Key insight

The answer is the first node visited after the target. The walk already knows how to get there, up or down, so remember only whether the target has been visited.

## Questions that lead there

1. Show `question`. In what order are the nodes visited? Which one comes first?
2. How would you find the answer with no cleverness at all? Show `whole-order`, then step through it.
3. Which values in that list did you really need?
4. Which nodes were visited after the answer was already known?
5. What is the one thing to remember as you walk? Show `stop-after-target`, then step through it.
6. At the target, which nodes are still waiting on the pile, and why those?
7. The parent of 8 is 7. Why isn't 7 the answer?
8. What if the target has a right child? Show `right-side-first`, then step through it.
9. What should come back when the target is the last node visited?

## Traps

- **Looking only below the target.** Ask: "What if it has no right child?" Let them run `two-left`. It returns -1, and the answer is 2.
- **Returning the parent when there is no right child.** Ask which nodes were already visited before the target. Let them run `climb-up`. The parent is 6, but the answer is 8, higher up.
- **Returning the right child itself.** Ask what is visited before that child. Let them run `low-subtree`. The right child is 75, but 60 is on its left and comes first.
- **Treating it as a search tree.** The next larger value is a different question. Let them run `unsorted-values`. No value is larger than 30, but the answer is 15.
- **Setting the flag before testing it.** The target then returns itself. Let them run `example-1`. It returns 4, and the answer is 5.

## Prerequisites

- Binary trees, and the inorder rule: left side, node, right side.
- A stack: the last item put on is the first taken off.
