## Pattern

Visit each digit of a number once, and test every digit against the whole number.

## Key insight

Divisibility is a property of the whole number. Each digit is tested against the original `num`, so the test must never use a number that has been shortened.

## Questions that lead there

1. How many digits can a number up to a billion have?
2. How can you get the last digit of a number without turning it into text?
3. After you take the last digit off, what is left, and what does that do to your test?
4. Which number should each digit be tested against?
5. Does a digit that repeats count once or each time it appears? What does the statement say?
6. How much work is there per digit?

## Traps

- **Testing against the shortened number.** Ask: "After you take the last digit off, what number are you dividing by it?" Let them run `six-and-three`.
- **Counting each distinct digit once.** Ask whether 1111 should give 1 or 4. Let them run `repeated-ones`.

## Prerequisites

- Remainder and integer division.
- Reading a number as a sequence of digits.
