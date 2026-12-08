## Pattern

Write a tree as a flat string in one fixed walk, with enough marks to rebuild its shape in one pass.

## Key insight

Values alone do not give the shape. A count of children at each node tells the reader when that node's children end, so the string can be read once from start to end.

## Questions that lead there

1. Two trees with the same values in the same order: can one string be right for both?
2. What does the reader need to know to place the next token?
3. If each node says how many children it has, where does a node's list end?
4. Which order of walking lets the reader keep up with a single pass?
5. What does the reader need to remember while it is halfway through a node's children?

## Traps

- **Values only.** Ask: "Two leaves under one root, what tells them apart?" Let them run `trap-siblings`.
- **A zero as the closing mark.** Ask: "What if a child's value is the same as your mark?" Let them run `trap-zero-child`.
- **Mirrored children.** Ask which order the children come back in. Let them run `typical-mixed`.

## Prerequisites

- Depth-first walks over a tree.
- Stacks, and why a stack can replace recursion.
