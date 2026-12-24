## Pattern

Writing a number in a base, last digit first, when the digits start at one instead of zero.

## Key insight

Count the columns before this one, `n - 1`. Divided by 26, that gives the row and the place in the row. The place picks the last letter, and the row is the column whose name goes in front.

## Questions that lead there

1. Show `question`. What comes after `Z`? What comes after `AZ`?
2. You could write every name in order until you reach the column. How many is that for the largest one?
3. Put 26 names in each row. Show the first stage of `sheet-rows`. What do the names in one row share?
4. Divide 27, 51 and 52 by 26. Which one gives a different row from its neighbours, and why?
5. Show the second stage. How many columns come before column 52? What do you get when you divide that by 26?
6. So what do the quotient and the remainder each tell you?
7. Row 1 has `A` in front and row 2 has `B`. What is in front of row 52? How would you find it?
8. Show `last-letter-first`, then step through it. Which letter is found first? When does it stop?
9. Show `no-letter-for-zero`. Before each step, ask what this version will write.

## Traps

- **Dividing the column number itself.** Ask which letter a remainder of 0 stands for. Let them run `multiple-of-26`.
- **Turning 0 into Z, but keeping the row.** Ask which row column 26 is in. Let them run `example-2`: the result is `AZ`, not `Z`.
- **Returning the letters in the order found.** Ask where the first letter found belongs in the name. Let them run `two-letter-end`.

## Prerequisites

- Division with a remainder.
- Building a string from characters.
