## Pattern

A fixed-length window that moves one step at a time along a string of digits, testing each piece it covers.

## Key insight

The number has only a few digits, so each piece is small. Read each piece, skip the zero ones, and test the rest against the whole number. Every piece is checked exactly once.

## Questions that lead there

1. How many pieces of length k does a number with d digits have?
2. Can you read one piece as a number without looking at the others?
3. What does a piece that reads as zero do to the divide?
4. Does a piece that starts with 0 still have a value?
5. Which start positions does your loop reach? Does it reach the last one?

## Traps

- **Dividing by a zero piece.** Ask what `num % 0` means. Let them run `zero-at-k-1`.
- **Skipping pieces that start with 0.** Ask whether 05 is a number. Let them run `leading-zero-piece`.
- **Stopping one piece early.** Ask which start position is the last one. Let them run `repeated-digits`.

## Prerequisites

- Converting between a number and its digit string.
- Slicing a string into pieces.
- Integer division and remainders.
