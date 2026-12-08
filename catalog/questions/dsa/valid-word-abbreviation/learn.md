## Pattern

Two strings read side by side, where one of them can stand for a run of unknown letters through a number.

## Key insight

A run of digits is one number. Read it whole, then skip exactly that many letters in the word.

## Questions that lead there

- What does a letter in the abbreviation have to match?
- How many letters does a number like twenty cover?
- How do you know the abbreviation has used up the whole word?

## Traps

- `full-skip-twenty` breaks a solution that reads each digit on its own.
- `zero-skip` breaks a solution that accepts a count of zero.
- `leading-zero` breaks a solution that accepts a count with a leading zero.
- `single-too-long` breaks a solution that stops checking once the word runs out, and skips past its end without noticing.

## Prerequisites

- Reading a string by index.
- Reading a run of digits as a number.
