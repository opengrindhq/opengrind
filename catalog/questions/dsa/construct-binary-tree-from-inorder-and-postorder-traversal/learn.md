## Pattern

Rebuild a tree from two traversals by reading one of them from the end, where the root always comes first.

## Key insight

The last postorder value is the root. Its position in the inorder list splits the other values into the left side and the right side. Reading postorder backwards gives the root, then the right side, then the left side. So a single backward pass, matched against the inorder list read backwards, places every node.

## Questions that lead there

1. Which postorder value must be the root of the whole tree? Why?
2. Where does that root sit in the inorder list? What does that tell you about the other values?
3. For a subtree on the right, which postorder values belong to it, and which come before it when you read backwards?
4. If you read postorder from the end, what do you meet first: the left side or the right side?
5. When have you finished a subtree while walking the inorder list backwards?
6. Which earlier nodes still wait for a child? What structure keeps them in order?

## Traps

- **Building the left side first.** Ask: "Postorder is read from the end. Which side's values come next in that reading?" Let them run `balanced-seven`.
- **Taking the first postorder value as the root.** Ask: "Where does the root sit in a postorder list?" Let them run `chain-right-five`.

## Prerequisites

- Inorder and postorder traversal, and how the root sits in each.
- Recursion, or a stack used in place of recursion.
