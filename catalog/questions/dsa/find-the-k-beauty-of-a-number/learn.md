## Pattern

A sliding window of fixed size: a piece of `k` digits moves one place at a time along the digits of `num`, and each piece gets one test.

## Key insight

A number of `d` digits has only `d - k + 1` pieces, and one division settles each piece. So visit every start position, read the piece as a number, skip it if it is zero, and count it if the remainder is 0.

## Questions that lead there

1. Show `question`. Which pieces of `k` digits can you see in this number?
2. You could look for the divisors of `num` first. How many divisions could that take? How many pieces are there instead?
3. Where can a piece start? What is the last start, in terms of the number of digits and `k`?
4. How does one division tell you whether a piece counts? Show `each-piece`, then step through it.
5. The same number came up at two positions. Why does it count twice?
6. Does a piece that starts with 0 still have a value? Show `leading-zero`, then step through it.
7. What if every digit of the piece is 0? What must happen before the division? Show `zero-piece`, then step through it.
8. How do you know the loop reached the last piece? Show `stops-early`, then step through it. Which row stays empty?
9. How many digits does the code read in total, for `d` digits and pieces of `k`?

## Traps

- **Dividing by a piece that reads as zero.** Ask what `num % 0` means. Let them run `zero-at-k-1`.
- **Skipping pieces that start with 0.** Ask what number 05 is. Let them run `leading-zero-piece`.
- **Stopping one start too early.** Ask which start is the last one. Let them run `repeated-digits`.

## Prerequisites

- Turning a number into text, and text into a number.
- Taking `k` characters of a text from a start position.
- Division and remainders.
