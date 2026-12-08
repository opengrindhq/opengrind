## Pattern

A number treated as a row of digits, where a change in order is the whole trick.

## Key insight

Turning a number reverses its digits, and each digit changes into another digit or is not allowed. Walking the digits from the last to the first builds the turned number in the right order, and one comparison at the end settles the answer.

## Questions that lead there

1. Turn 89 by hand. Which digit is first in the turned number?
2. Does each digit keep its place when the number is turned?
3. What happens to a zero at the end of a number?
4. What should happen as soon as one digit can't be turned?
5. Once you have the turned number, what do you compare it with?
6. Can two different numbers have the same turned form?

## Traps

- **Turning each digit in place.** Ask which digit of 69 is first after turning. Let them run `trap-in-place`.
- **Rejecting a turned number with a leading zero.** Ask what the statement says about leading zeros. Let them run `trap-leading-zero`.

## Prerequisites

- Getting digits from a number with division and remainder.
- Building a number one digit at a time.
