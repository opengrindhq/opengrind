## Pattern

A stack: read a prefix expression from its end, keep the finished pieces, and let each operator take the top two.

## Key insight

An operator's left operand starts right after it, and its right operand starts where the left one ends. Read from the end, both are finished when the operator comes. The left one was finished last, so it is on top, and the right one is directly under it.

## Questions that lead there

1. Show `question`. The braces mark the two operands of `*`. From the string alone, how would you find where the left one ends?
2. If you read from the front, do you know that when you meet the `*`?
3. Which operator always has two plain letters after it? Why?
4. Those three characters become one piece. Which operator is easy now, and how much of the string would you read again to find it?
5. Read each character only once, from the end. Which pieces must you remember when an operator comes?
6. Which two of them does it take, and which one is the left operand? Show `waiting`, then step through it.
7. When the `+` takes its two pieces, why does the piece at the bottom stay?
8. One piece is left. In what order must its parts be written? Show `write-out`, then step through it.
9. What if the first piece taken goes on the right? Show `swapped`, then step through it.
10. Why keep the parts of a piece, and not join its text at every operator?

## Traps

- **Changing the sides.** Ask: "Which operand starts right after the operator?" Let them run `swap-trap`.
- **Wrapping a lone letter.** Ask whether a single letter is an operation. Let them run `single-letter`.
- **Forgetting the outermost pair.** Ask how many operations `+aa` has, and how many pairs it needs. Let them run `same-letter`.

## Prerequisites

- Reading a string by position, also from its end.
- A list you can add to and take from at one end.
- What the left and right operand of an operator are.
