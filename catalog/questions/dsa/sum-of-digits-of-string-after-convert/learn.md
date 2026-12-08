## Pattern

Convert, then repeat one simple step until the job is done.

## Key insight

The converted value can be far too big for a number type, but you never need it as a number. Digits can be read from text, and the digit sum only ever needs one digit at a time.

## Questions that lead there

1. How does each letter become a number, and how many digits can that number have?
2. Once the whole string is converted, what is the largest number of digits it can have?
3. What does one digit sum give you, and does it still need more work?
4. How many digit sums are asked for in total?
5. Do you need the full converted number after the first pass, or only its digits?

## Traps

- **Summing the letter positions.** Ask: "What is the digit total of the letter z, and what is its position?" Let them run `two-digit-letters`.
- **Stopping after one pass.** Ask: "When does the digit total reach a single digit, and what happens to the count k?" Let them run `ijkl-two-passes`.
- **Treating a letter as one digit.** Ask: "What happens to a letter whose position has two digits?" Let them run `zero-digit-inside` and `two-digit-letters`.

## Prerequisites

- Strings and reading characters one at a time.
- Converting a digit character to a number and back.
