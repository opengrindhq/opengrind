## Pattern

Simulate the grade-school method: multiply digit by digit, keep track of place values, and carry at the end.

## Key insight

Each pair of digits, one from each number, always lands in the same column of the answer. That fixes where every product goes, so the carries can wait until the end.

## Questions that lead there

1. How would you multiply 15 by 27 on paper? Which digits multiply which?
2. For digits in places i and j, which column of the answer do they land in?
3. What if a column total is bigger than 9?
4. Where does the carry go, and in what order do you need to handle the columns?
5. What could leave zeros in front of the answer, and how would you remove them?

## Traps

- **Carrying too early or not at all.** Ask what a column total of 18 looks like written as digits. Let them run `middle-carry`.
- **Leading zeros.** Ask what the answer is when one number is zero. Let them run `zero-first`.
- **Off by one column.** Ask which column the units digit goes in. Let them run `two-by-ten`.

## Prerequisites

- Place value and the grade-school method for multiplication.
- Working with strings digit by digit.
