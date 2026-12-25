## Pattern

An invariant: find what a move can never change, then pick the best result that keeps it.

## Key insight

A move can shift a minus sign to a neighbour, or cancel two of them. So an even count of negatives can all go. An odd count leaves one minus sign, which can sit on any cell, and it costs least on the smallest size. A zero takes it for free.

## Questions that lead there

1. Show `question`. What is the best total you could hope for, if every number could be positive?
2. Flip a negative cell with a positive neighbour. Where is the minus sign now?
3. Flip two negative cells that touch. How many minus signs are left?
4. So how would you clear three minus signs that are far apart? Show `push`, then step through it.
5. One is left at the end. Could another order of moves have removed it?
6. Which cell should hold it? Ask for a guess, then show `try-everywhere` and step through it.
7. How much does the total drop when a cell of size 6 is subtracted, not added?
8. Which facts about the grid gave us the answer? Do we need to make any move to find them? Show `count`, then step through it.
9. What happens to a minus sign that is pushed onto a zero?

## Traps

- **Turning every number positive.** Ask: "How many minus signs did you start with? Can a move remove just one of them?" Let them run `one-negative`.
- **Choosing the smallest negative cell.** Ask: "Must the cell left negative be one that is negative now?" Let them run `small-positive-cell`.
- **Taking off the smallest size once, not twice.** Ask what a number adds when it is positive, and what it adds when it is negative. Let them run `one-negative-large-cells`.

## Prerequisites

- Reading a grid of rows and columns.
- Absolute value: the size of a number without its sign.
- Odd and even counts, and what adding or taking away two does to them.
- Using a 64-bit integer when a total can get large.
