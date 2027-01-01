## Pattern

Group the numbers by a value they share, count each group with a formula, and get a range from two counts that start at 1.

## Key insight

The numbers with root `s` run from `s × s` to `s × s + 2s`, and exactly three of them are multiples of `s`. So only the last row ever needs checking.

## Questions that lead there

1. Show `question`. What is the root of 7, and is 7 lucky?
2. How would you count with no cleverness at all? Show `every-number`, then step through it.
3. How many visits is that when the range is 1 to 10^12?
4. Which numbers have root 3? Where does that run start, and what stops it?
5. Show `rows-by-root` up to the rows. Which numbers in the row of 4 can be divided by 4? Now show the lucky numbers.
6. Why can't a row hold a fourth one? Compare `s × s + 3s` with the next square.
7. How many lucky numbers are there from 1 to 13? Which rows need no checking?
8. That count starts at 1. How do you get only the ones from 5 to 13? Show `count`, then step through it.
9. What should the count up to 0 return?

## Traps

- **Counting only the square in the last row.** Ask which other multiples of the root may still fit. Let them run `partial-block-trap`.
- **Counting the last row in full.** Ask whether 12 belongs in a range that stops at 10. Let them run `example-1`.
- **Taking away one number too many.** The second count must stop just before the range starts. If it includes the first number, a lucky one is lost. Let them run `example-2`, which starts at 4.
- **Looping over every root.** It is right, but the sum of equal rows is one multiplication. Ask what each complete row adds.

## Prerequisites

- Integer division and remainders.
- The whole part of a square root.
- Squares of neighbouring numbers: `(s + 1) × (s + 1)` is `s × s + 2s + 1`.
