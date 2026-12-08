## Pattern

A tree written out as text in one fixed order, where a node's text depends on its children's text.

## Key insight

A node's text is its value, then its children, each in its own parentheses. Empty pairs are needed in only one case: a right child with no left child. Writing the text in order, a piece at a time, gives the answer without needing the children's text first.

## Questions that lead there

1. What does the string for a single node look like?
2. What does the string for a node with two leaf children look like?
3. Which empty pairs are needed, and which are only clutter?
4. Which child is written first, and how does that show in the string?
5. If you write pieces in order, what must you remember for later?

## Traps

- **Dropping the empty pair on the right.** Ask: "What does a reader see for a node with only a right child?" Let them run `right-only-child`.
- **Writing empty pairs everywhere.** Ask what a leaf should look like. Let them run `single-leaf`.

## Prerequisites

- Preorder traversal of a tree.
- Recursion, and the same idea written with an explicit list.
