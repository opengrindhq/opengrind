## Pattern

Find the root, split the rest into a left part and a right part, and repeat the same method on each part.

## Key insight

The first preorder value is the root. The next preorder value starts the left part, and its place in postorder shows where that part ends. That fixes how many values go left, and the rest go right.

## Questions that lead there

1. Which value comes first in preorder, and which comes last in postorder?
2. What comes next in preorder after the root?
3. In postorder, where does the left part end?
4. So how many values does the left part hold?
5. What is left over for the right part, in each list?
6. Why can the same two lists fit more than one tree?

## Traps

- **Counting the left part from the wrong index.** Ask: "Does the left part include its own root?" Let them run `full-three`.
- **Only building left children.** Ask: "Where do the values of the right part go?" Let them run `both-sides-trap`.

## Prerequisites

- What preorder and postorder traversals visit, in order.
- Recursion over pieces of an array, with a start position for each.
