## Pattern

A stack: finished pieces wait in the order they were finished, and each operator takes the two newest, in one pass from left to right.

## Key insight

An operator comes right after its two operands. The right one was finished last, so it is on top. The left one is directly below it. The operator, then the left piece, then the right piece is a finished piece too. To avoid copying, let an operator's position stand for its whole piece, and write the answer from the links at the end.

## Questions that lead there

1. Show `question`. What is the left operand of the `*`, and what is its right one?
2. How do you write `ab+` in prefix form? And a single letter?
3. In `ab+c*`, what does the `*` need from `ab+` once that part is finished?
4. When an operator arrives, which two finished pieces belong to it? Why can't it be any others?
5. Which of those two is the right operand? Show `join`, then step through it.
6. How often is the letter `a` copied in that run? What happens in `ab+c+d+`, and in a longer chain?
7. Which part of that work do you need, and which part is only copying? What could stand for a whole piece?
8. Show `link`, then step through it. What does position 2 stand for once the `+` is linked?
9. Where does the prefix form start, and what comes after each operator?
10. Which operand must go on the second stack first? Show `write`, then step through it.

## Traps

- **Swapping the two operands.** Ask: "Which of the two pieces was finished last?" Let them run `minus-pair`, then show the picture of the wrong order.
- **Reversing the string.** The operators do come first, but the letters come out backwards. Ask what `ab+c*` gives. Let them run `example-1`.
- **Putting the left operand on the second stack first.** Ask which of the two is then written first. Let them run `reversed-minus`.

## Prerequisites

- Reading a string from left to right.
- A list you can add to and take from at one end.
- Preorder: a node, then its left side, then its right side.
