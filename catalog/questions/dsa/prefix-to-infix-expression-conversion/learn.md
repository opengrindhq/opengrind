## Pattern

Reading an expression in an order where each operator meets its finished operands, then joining the finished pieces as you go.

## Key insight

In prefix form, the operands of an operator are the two complete pieces that come right after it. Read from the end, those pieces are already built when you reach the operator, and the most recent ones are exactly its operands.

## Questions that lead there

1. In a string of three characters, one operator and two letters, which letter belongs on the left of the operator in the output?
2. If you read from the left, do you know an operator's operands when you first see it?
3. Which character of the string is always a finished piece on its own?
4. When an operator comes up, which pieces must it use, and which of those is the left one?
5. After it is combined, where does the new piece wait for the next operator?
6. In what order must the operators be handled, so that no piece is used before it is finished?

## Traps

- **Swapping the operands.** Ask which piece is popped first and which side it belongs on. Let them run `swap-trap`.
- **Wrapping a lone letter.** Ask whether a single letter is an operation. Let them run `single-letter`.
- **Forgetting the outermost pair.** Ask how many parentheses a single operator gets. Let them run `same-letter`.

## Prerequisites

- Stacks: push, pop, and what last-in, first-out means.
- Reading a string by index, including backwards from its end.
