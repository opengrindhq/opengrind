## Pattern

Read the nodes in order and keep track of the path from the root to the latest node. Each new node hangs off the path at the level above it.

## Key insight

In a preorder walk, a node comes right after its parent (if it is the first child) or right after the parent's finished left subtree (if it is the second). So the parent of any node is always on the path from the root to the node written just before it. Cutting that path back to the node's depth leaves the parent on top.

## Questions that lead there

1. Which node is the parent of the node that follows a leaf? How far up the walk is it?
2. What does a node's number of dashes tell you about where its parent sits in the walk?
3. If you kept every node you have read, how would you find the nearest one a level above?
4. Once you have that path, what do you do with nodes you no longer need?
5. A node has only one child. Which slot does that child fill, and why?
6. Could a sibling ever be the right parent?

## Traps

- **Trusting the previous node.** Ask who the parent of a node is when the node before it was a leaf. Let them run `mixed-small`.
- **Keeping a sibling on the path.** Ask what the path should look like after a branch ends. Let them run `sibling-trap`.
- **Reading the values.** Ask what happens to a value that has several digits. Let them run `top-values`.

## Prerequisites

- Binary trees and preorder traversal.
- Using a stack to keep track of the current path.
- Parsing a string by reading runs of characters.
