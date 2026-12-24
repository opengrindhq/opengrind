## Pattern

Inorder walk of a tree: every node comes between its left side and its right side, so nodes wait on a stack while their left side is visited.

## Key insight

The node passed most recently is the next one to record, because it sits in the left side of every other waiting node. When it comes off the stack its left side is done, so record it and move to its right child.

## Questions that lead there

1. Show `question`. Which value comes first in the list? What is on the left of 6, and what is on its right?
2. When is any one node allowed to be recorded?
3. What three things, in what order, would a recursive function do at a node? Show `between-its-sides`, then step through it. When a node turns green, what colour is its left side? What about its right side?
4. Node 5 has no left child. What does that change?
5. Now without recursion. Walking down from 6 to 9, which nodes did we pass and not record?
6. After 9 is recorded, which of them comes next? Is it the first one we passed, or the last?
7. So what should hold the waiting nodes? Show `walk-with-a-pile`, then step through it.
8. After a node is recorded, where does the walk go? What if there is no right child?
9. Stop after node 6 is recorded. Nothing is waiting. Is the walk over?

## Traps

- **Recording before the left side.** Ask which comes first in a new tree, where 5 is the left child of 6. Let them run `preorder-trap`.
- **Dropping the right side.** Ask what happens to a node whose only child is on the right. Let them run `forget-right-trap`.
- **Right side first.** Ask which side the order starts with. Let them run `mirror-trap`.
- **Stopping when the stack is empty.** Ask what is left after the root of a chain of right children is recorded. Let them run `right-chain`.
- **Reading an empty tree's root.** Let them run `empty-tree`.

## Prerequisites

- Binary trees: nodes, children, leaves, and what a subtree is.
- Recursion on a tree.
- A stack: the last item added is the first one taken off.
