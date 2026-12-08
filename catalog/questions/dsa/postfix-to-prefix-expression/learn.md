## Pattern

Scan once, and at each operator combine the last two finished pieces, the same way postfix is evaluated.

## Key insight

In postfix, an operator's operands are the two pieces just before it, and the right operand is the one closest to it. Once you know that, the prefix form is the operator followed by its left piece and then its right piece, applied to every piece.

## Questions that lead there

1. In `ab-`, which letter is the left operand? Which one does the minus act on first?
2. When you read an operator, how many pieces are waiting, and which two belong to it?
3. Once a piece is finished, what does the next operator need from it?
4. Could you write the prefix of the whole expression as the operator, then the prefix of each operand?
5. How would you make that walk visit the operator first?

## Traps

- **Swapping the two operands.** Ask which letter stands on the left of the minus sign. Let them run `minus-pair`.
- **Popping the left operand first.** Ask which operand was read last. Let them run `reversed-minus`.
- **Returning nothing for a single letter.** Ask what the prefix of one letter is. Let them run `example-3`.

## Prerequisites

- Reading an expression left to right while keeping a stack.
- Preorder traversal of a binary tree.
