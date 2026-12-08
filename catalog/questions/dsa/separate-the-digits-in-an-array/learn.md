## Pattern

Expand each item in a list into the parts it is made of, keeping the original order.

## Key insight

The output is the digits of each number, read in their normal order, one number after another. Order matters at two levels: between numbers and inside each number.

## Questions that lead there

1. For one number, what list of digits should it produce?
2. How many digits can a number here have?
3. If you find the digits by remainder, which end do you get first?
4. How do you make the digits of one number come out in reading order?

## Traps

- **Splitting into tens and units.** Ask how many digits 101 has. Let them run `three-digit-trap`.
- **Reversed digits.** Ask in which order the remainders arrive. Let them run `reverse-trap`.
- **Equal numbers.** Repeated values must still appear in full each time. Let them run `same-values`.

## Prerequisites

- Decimal digits of a number.
- Building a list in order.
