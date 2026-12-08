## Pattern

A pattern that repeats in a fixed grid. Find the rule that tells one cell from another, and read it off the name.

## Key insight

Each move to a neighbouring square changes one coordinate by one. So the colour changes at every move, and the colour of any square depends only on how far it is from a known square.

## Questions that lead there

1. Look at a single row. What colour is the next square along?
2. What colour is the square after that one?
3. Which squares share a colour with a1?
4. If you move one square up, what changes in the name of the square?
5. What single number, built from the column and the row, tells you the colour?

## Traps

- **Judging a square by its row alone.** Ask what the squares on row 1 look like from left to right. Let them run `e1-edge`.
- **Checking only one kind of white square.** Ask them to list every white square on the bottom row. Let them run `b1-edge`.

## Prerequisites

- Reading a two-character string and turning a letter into a number.
- Odd and even numbers.
