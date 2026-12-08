## Pattern

Compare two numbers bit by bit, then count the places where they disagree.

## Key insight

The places where two numbers disagree are exactly the 1 bits of their XOR. Once you have that one number, counting its 1 bits is the whole job.

## Questions that lead there

1. Write both numbers in binary. In which columns do they disagree?
2. Is there one operation whose result has a 1 exactly in those columns?
3. How many bit positions can a number in the limit use?
4. Once you have that result, how would you count its 1 bits?
5. Can you clear the lowest 1 bit in a single step, and what does that do to the count?

## Traps

- **Stopping at 30 bit positions.** The limit goes up to 31 bits. Ask: "How high can a bit position go?" Let them run `one-bit-high`.
- **Counting only one number.** Ask whether the other number matters. Let them run `only-y-bits`.

## Prerequisites

- Binary numbers and columns of bits.
- Bitwise operators: XOR, AND and shifts.
- Counting set bits with a loop.
