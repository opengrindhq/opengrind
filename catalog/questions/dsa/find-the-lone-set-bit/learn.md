## Pattern

One test on the bits of a single number, then one read-out of the position.

## Key insight

A number has exactly one set bit when clearing its lowest set bit leaves zero. Zero passes that test too, so it needs its own check. Once the test passes, the answer is the number of bits the value has.

## Questions that lead there

1. Write 1, 2, 4 and 8 in binary. How many ones does each have?
2. Write 6 in binary. Why does it fail the test?
3. Subtract one from 8. Which bits change?
4. What does that tell you about the bit you want to keep?
5. What is special about zero when you do the same test?
6. Once the test passes, which position is the one bit in?

## Traps

- **Calling zero a single bit.** Ask what the binary form of zero contains. Let them run `zero-input`.
- **Counting positions from zero.** Ask where the statement says the lowest bit sits. Let them run `bit-two`.
- **Stopping at the first set bit.** Ask what the bits above it are doing. Let them run `low-set-high-set`.

## Prerequisites

- Binary numbers and what a set bit is.
- Bitwise AND and shifts.
