## Pattern

Postorder walk of a tree: every node comes after both of its sides, so nodes wait on a stack until their sides are done.

## Key insight

A side records its own top node at the very end. So when the last node recorded is a node's right child, the whole right side is done and the node can be recorded.

## Questions that lead there

1. Show `question`. Which value must come last in the list, and which one comes first?
2. When is any one node allowed to be recorded?
3. What three things, in what order, would a recursive function do at a node? Show `both-sides-first`, then step through it. What colour are a node's children when it is recorded?
4. Now without recursion. Read the finished list backwards. Where is each node, compared with its two sides?
5. Which child do you push first to get that order? Show `mirrored-walk`, then step through it.
6. What does that version have to hold until the end?
7. To record in the true order, we go down the left side and keep the nodes on a stack. When a node comes to the top, which of its sides is done?
8. It comes to the top a second time. What is different now? Which node was recorded just before?
9. So what one thing do you need to remember? Show `last-says-done`, then step through it.
10. What would happen at node 3 if you didn't remember it?

## Traps

- **Recording a node before its sides.** Ask where the root's value sits in the list. Let them run `preorder-trap`.
- **Right side before left.** Ask which side is finished first. Let them run `mirror-trap`.
- **Recording between the sides.** Ask whether the root comes before or after its right child. Let them run `inorder-trap`.
- **Comparing values instead of nodes.** Ask what happens when a left child and a right child hold the same number. Let them run `all-same`.
- **Reading an empty tree's root.** Let them run `empty-tree`.

## Prerequisites

- Binary trees: nodes, children, leaves, and what a subtree is.
- Recursion on a tree.
- A stack: the last item added is the first one taken off.
