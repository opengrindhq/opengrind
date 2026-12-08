## Pattern

Count set bits by working with the bits of an integer directly.

## Key insight

Subtracting one from a number flips its lowest 1 bit and everything below it. Combining the two with AND clears exactly that one bit. Each step removes one 1, so the loop runs once for every 1 in the number, not once for every bit.

## Questions that lead there

1. What does the lowest bit of a number tell you about it?
2. What does subtracting one do to the binary form of a number?
3. If you could remove one 1 bit per step, how many steps would you need?
4. Which bits does AND keep when you combine n with n minus 1?
5. When does the loop stop?

## Traps

- **Stopping the loop one step early.** Ask: "What does the loop do when only one 1 bit is left?" Let them run `one`.
- **Looking at too few bit positions.** Ask: "What is the highest bit a number up to 2 to the power 31 minus 1 can have?" Let them run `top-bit-thirty`.
- **Large inputs.** Ask whether the answer changes when n is near the largest allowed value. Let them run `max-value`.

## Prerequisites

- Binary notation and place values.
- Bitwise AND, shifts and subtraction on integers.
