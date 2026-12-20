## Pattern

Build a sum from bit operations instead of arithmetic. Each round handles the bits that do not overlap and passes the overlap on, one place to the left.

## Key insight

For each bit position, XOR gives the sum of the two bits without any carry. AND finds the positions where both bits are 1, and those positions send a carry one place to the left. The sum is the XOR result plus the carries, so the same step applies again to that new pair. Repeat until no carry is left.

## Questions that lead there

1. How do you add two numbers by hand, one column at a time?
2. In one column, what does a plain sum give when nothing is carried in? Which operator does that for two bits?
3. Where does a carry come from? Which operator finds the positions where both bits are 1?
4. Where does that carry belong in the next step?
5. What would you do with the new pair of numbers?
6. How would you know when to stop?

## Traps

- **Dropping the carries.** Ask: "What should 6 plus 6 give?" Let them run `equal-positive`.
- **Doing only one round.** Ask: "After one round, can a carry still be waiting?" Let them run `carry-chain`.
- **Negative numbers in Python.** Ask: "What does a negative number look like in binary, and how many bits does Python keep?" Let them run `minus-one-and-one`.

## Prerequisites

- Binary numbers and how negative numbers are stored in two's complement.
- The bitwise operators AND, XOR and left shift.
