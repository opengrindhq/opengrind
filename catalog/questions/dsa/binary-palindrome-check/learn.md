## Pattern

Bit manipulation on a whole number. Rebuild the number with its bits in reverse order, then compare it with the original.

## Key insight

If you take the bits of a number from the bottom and stack each one onto a new number, the new number has its bits reversed. Two numbers are equal only when their binary forms are equal, so one comparison settles the palindrome question.

## Questions that lead there

1. Write the binary form of 9 and of 10. What do you notice about each string?
2. Which bits of the string have you already compared, and which have you not?
3. If you read the bits from the bottom, where does each one land in the new number?
4. When does the new number stop growing, and what is it then?
5. Why does equal value mean equal binary form?

## Traps

- **Checking only the ends.** Ask: which bits of the number did you never look at? Let them run `eleven`.
- **Reading the number in base ten.** Ask: which base does the question name? Let them run `six`.
- **Reversing a fixed number of bits.** Ask: what happens to the zeros above the top bit of the number? Let them run `three`.

## Prerequisites

- Binary form of a whole number, and dividing by two.
- Shifting and masking the lowest bit.
