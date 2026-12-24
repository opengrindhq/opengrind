## Pattern

A stack that follows nested parentheses, so one read of the text always knows which node it is inside.

## Key insight

The parent of the next number is the innermost node still open. A closing parenthesis finishes that node, and the one before it is innermost again. A count of used sides, which an empty pair also raises, tells left from right.

## Questions that lead there

1. Show `question`. What does the number at the front of the string tell you? What about the two groups after it?
2. Look only at the text inside the first group. What does it describe?
3. So how could one routine build the whole tree? Show `split`, then step through it.
4. How many boxes is 14 read in? What happens in a very deep tree?
5. Suppose you read the string only once. When you reach a number, which node is its parent?
6. When you read a closing parenthesis, which node is finished? Which one are you back inside?
7. What do you have to remember for each node that is still open? Show `open-nodes`, then step through it.
8. Stop at the empty pair. No node was made, so what changed?
9. Only the last node in the row ever leaves. What is a row like that called?

## Traps

- **Dropping the minus sign.** Ask what a minus sign in front of a value means. Let them run `negative-mixed`.
- **Swapping the sides.** Ask which group comes first in the string. Let them run `left-then-right`.
- **Skipping an empty pair.** Ask which side the next group belongs to after one. Let them run `empty-left`.
- **Reading one digit at a time.** Ask how they know where a number ends. Let them run `example-1`.

## Prerequisites

- Reading a string one character at a time.
- Binary trees, with left and right children.
- Stacks: adding and removing at the end only.
