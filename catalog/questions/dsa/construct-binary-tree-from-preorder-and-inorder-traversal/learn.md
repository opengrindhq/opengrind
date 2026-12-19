## Pattern

Split and repeat: the root cuts both lists into two smaller problems of the same kind. Then a position map and a stack do it in one pass.

## Key insight

The first preorder value is the root, and its place in the inorder list says which values are on its left. If the sides are built in the order preorder lists them, left side first, each side's root is just the next unused preorder value.

## Questions that lead there

1. Show `question`. What does preorder list first? What does inorder list first?
2. Which value must be the root of the whole tree?
3. Find that value in the inorder list. Which values are on its left side, and how many are there?
4. In preorder, where does that left side sit? Where does the right side start?
5. After the cut, what is each side? Show `cut`, then step through it.
6. What does each piece cost to cut? What happens on a tree that is one long chain?
7. How could you find a value's inorder position in one step?
8. Without copying the lists, how do you know which preorder value is a side's root?
9. In what order must the sides be built for that to work? Show `one-pass`, then step through it.
10. Why use a stack rather than recursion here?

## Traps

- **Building the right side first.** Ask which side preorder lists right after a node. Let them run `balanced`.
- **Cutting the left side one short.** Ask where the left range ends: just before the root, or one earlier? Let them run `right-leaning`.
- **Recursing on a chain.** Ask how deep the calls go when every node has one child. Let them run `large-left-chain`.

## Prerequisites

- What preorder and inorder list, and in what order.
- Maps from a value to its position.
- Replacing recursion with a stack.
