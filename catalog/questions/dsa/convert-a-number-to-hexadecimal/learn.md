## Pattern

Repeated division with remainders, working from the lowest digit up, in base 16.

## Key insight

Every digit comes from the remainder after dividing by 16, and dividing drops that digit. A negative number is easier to handle once you see it as a large positive number in the 32-bit range.

## Questions that lead there

1. How do you get the last decimal digit of 407? How would you get the last hex digit?
2. After you have the last digit, what should you do to the number before finding the next one?
3. Which digits are there beyond 9? How will you write them?
4. What is the largest number of hex digits a 32-bit value can need?
5. If `num` is -1, what does its 32-bit form look like, and how many digits does it have?
6. What value can you add to a negative number to get its 32-bit form?

## Traps

- **Negative numbers as a minus sign.** Ask what the statement says about the form of a negative number. Let them run `trap-minus-fifteen`.
- **Zero gives nothing.** Ask what the loop returns when it never runs. Let them run `zero-input`.

## Prerequisites

- Integer division and remainders.
- The idea of a fixed-width binary number, at least informally.
