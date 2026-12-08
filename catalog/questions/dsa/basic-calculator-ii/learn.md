## Pattern

Read an expression once, and let the most recent term stay open until a plus or minus closes it.

## Key insight

Times and divide only change the term they belong to. Plus and minus are the only operators that finish a term. So one open term and a running total are enough, and no list of terms is needed.

## Questions that lead there

1. What does a plain left-to-right calculator give for two plus three times four? Is that what maths says?
2. When a times arrives, which number does it act on?
3. Which part of the answer can still change after a plus arrives?
4. Where can the open term go while it waits for a times or divide?
5. When a plus or minus arrives, what happens to the open term?
6. A divide of a negative number: what rounding does the question ask for?

## Traps

- **Strictly left to right.** Times and divide come first. Let them run `precedence-trap`.
- **Keeping the fraction.** A quotient is cut down before the next times. Let them run `division-trap`.
- **Rounding a negative quotient down.** A subtracted term is negative, and dividing it must cut toward zero, not down. Let them run `negative-through-products`.
- **Losing a subtracted term.** A minus must carry its sign into the open term. Let them run `negative-midway`.

## Prerequisites

- Reading a string one character at a time, with a running number built from digits.
- Integer division and what it does with negative numbers.
- Why an operator needs to know which term it acts on.
