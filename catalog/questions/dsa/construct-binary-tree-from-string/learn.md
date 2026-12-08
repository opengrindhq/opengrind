## Pattern

Building a structure from text that nests with brackets, read in one pass with a record of where you are.

## Key insight

The parentheses tell you where each node's subtree starts and ends. The innermost open node is the parent of the next number. Track the open nodes and which child slot each one is on, and the whole tree falls out of one pass.

## Questions that lead there

1. What does the number at the start of a group tell you about the tree?
2. What does a pair of parentheses tell you about the number before it?
3. When you read a number, which node is its parent? How do you know?
4. When you see a closing parenthesis, which node do you go back to?
5. How do you tell the left child from the right child when both are given?
6. What should an empty pair do to the slot count?

## Traps

- **Minus signs.** Ask what a minus sign in front of a value means. Let them run `negative-mixed`.
- **Swapping sides.** Ask which group comes first in the string. Let them run `left-then-right`.
- **Empty pairs.** Ask whether an empty pair changes which side the next child goes to. Let them run `empty-left`.

## Prerequisites

- Reading a string one character at a time.
- Binary trees, with left and right children.
- Stacks, pushing and popping.
