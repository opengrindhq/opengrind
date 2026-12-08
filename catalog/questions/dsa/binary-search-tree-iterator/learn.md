## Pattern

Replay an in-order walk one step at a time, keeping only the path that is still waiting.

## Key insight

In-order visits the left side first, then the node, then the right side. The nodes still waiting can be kept on a stack. Each call takes the top node, and the left path of its right child goes on in turn. Every node enters and leaves the stack once.

## Questions that lead there

1. Which value must come out first, and where does it sit in the tree?
2. After you return a value, which values are still waiting, and where are they?
3. Once you return a node, which new nodes become waiting, and in what order?
4. What decides whether has_next can say true?
5. Why does each node go onto the waiting list only once?

## Traps

- **Returning the root first.** Ask which value a walk that visits the root first returns first. Let them run `preorder-trap`.
- **Dropping the right side of a node.** Ask where the values on the right go after you return the node. Let them run `right-spine-trap`.

## Prerequisites

- In-order traversal of a binary tree.
- A stack for a walk that pauses and resumes.
