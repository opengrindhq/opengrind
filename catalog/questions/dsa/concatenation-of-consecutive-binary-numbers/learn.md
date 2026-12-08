## Pattern

Build one big number a piece at a time, and keep it small by taking the remainder after every piece.

## Key insight

Writing a new piece after everything else is the same as moving the running value over by the piece's width and then adding the piece. The width is the number of binary digits in that piece, not in `n`. Taking the remainder after each step is safe, because the remainder of a sum or a shifted value only depends on the remainder of what it came from.

## Questions that lead there

1. If you joined the strings first, how many digits would the answer have for 100,000?
2. Take `n` equal to 2. What is the value of `1` then `10`? Can you get the same value from the running value after `1`?
3. How many places does the running value move when the next piece is `10`? What about `11`, `100`, or `101`?
4. Which number decides that move: the piece itself, or `n`?
5. Once the running value is large, which step can you do with the remainder so the numbers stay small?

## Traps

- **One width for every piece.** Ask: "How many binary digits does the number 2 take? What width does your code give it?" Let them run `width-of-n-trap`.
- **A 32-bit running value.** Ask: "The string for 1 to 11 has 33 digits. What does a 32-bit integer keep?" Let them run `wrap-trap`.

## Prerequisites

- Writing whole numbers in binary.
- Modular arithmetic: a remainder of a sum or product can be taken at each step.
- Bit operations on integers.
