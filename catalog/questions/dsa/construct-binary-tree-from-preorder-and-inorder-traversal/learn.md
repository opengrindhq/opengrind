## Pattern

Split and repeat: the root divides both lists into two smaller problems of the same kind.

## Key insight

The first preorder value is the root. Its place in the inorder list tells you how many values belong to its left side. That count is where to cut the preorder list, so no search through the lists is needed.

## Questions that lead there

1. Which value in the preorder list is always the root?
2. Where does that value sit in the inorder list, and what lies on each side of it?
3. How many values belong to the left side? Where does that leave the right side in the preorder list?
4. After you cut both lists, what is the same problem again?
5. What does finding the root cost if you scan the inorder list each time?
6. How could you find a value's inorder position in one step?

## Traps

- **Cutting the left side one short.** Ask what sits just before the root in inorder. Let them run `right-leaning`.
- **Building the right side first.** Ask which side the preorder list gives first. Let them run `balanced`.
- **Assuming the tree is balanced.** Ask what happens when every node has only one child. Let them run `left-chain`.

## Prerequisites

- What the preorder and inorder traversals list first.
- Maps from a value to its position.
- Replacing recursion with a stack.
