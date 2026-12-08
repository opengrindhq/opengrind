## Pattern

Count by place value with a formula, instead of going through every number.

## Key insight

Each place value's column is a repeating block: a run of zeros as long as the place value, then a run of ones as long as the place value. Count the complete blocks up to n, then the ones in the leftover. Do that for every place value and add the results.

## Questions that lead there

1. How many numbers are there from 1 to n? How long would a loop over them take at a billion?
2. Look only at the lowest place value. What pattern do its digits follow as you count up?
3. For a higher place value, what does one full repeat look like? How long is it?
4. How many whole repeats fit up to n, and what is left over?
5. How many ones does the leftover add to that column?
6. What do you do with that for every place value?

## Traps

- **Dropping the leftover.** Ask what the numbers after the last full repeat carry in that column. Let them run `two`.
- **Forgetting the modulus.** Ask what the total becomes at the top of the range. Let them run `overflow`.

## Prerequisites

- Binary representation and what a set bit is.
- Integer division and remainder.
