## Pattern

Reading the digits of a number with a remainder and a division by 10, while a copy keeps the original number for every test.

## Key insight

`num` has two jobs: it brings up the digits, and it is what each digit is tested against. Reading the digits shrinks it. So keep a copy, `original`, and test every digit against that.

## Questions that lead there

1. Show `question`. What does it mean for one of these digits to divide the number?
2. How would you do it by hand, or with the number as text? How many divisions is that?
3. Without text, how can you get the last digit of a number? How do you take it off?
4. After you take the last digit off, what is left in `num`? What does the next test need?
5. What could you keep before you start? Show `same-number`, then step through it. Which column shrinks, and which one doesn't?
6. How do you know that no digit was skipped when the loop stops?
7. What if there is no copy? Show `after-the-cut`, then step through it. Which digit is missed, and why?
8. Does a repeated digit count once, or at each position? Show `every-position`, then step through it.
9. How many passes does the loop make for a number of nine digits?

## Traps

- **Testing against the number that is left.** Ask: "After you take the last digit off, which number are you testing it against?" Let them run `six-and-three`, where the 6 is missed.
- **Counting each different digit once.** Ask whether 1111 should give 1 or 4. Let them run `repeated-ones`.

## Prerequisites

- Remainder and integer division.
- Reading a number as a row of digits.
