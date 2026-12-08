## Pattern

A single bit trick: find one set bit in a binary number and report where it sits.

## Key insight

Negating a number flips every bit above its rightmost set bit and leaves the bits below it at zero. So `n & -n` keeps only the rightmost set bit. Its bit length is the position you want.

## Questions that lead there

1. Write 12 in binary. Which bit is the rightmost set one, and what are the bits to its right?
2. How many steps would it take to check bits one at a time from the right?
3. Negate a small number in binary, adding 1 to its complement. What happens to the bits above the rightmost set bit?
4. What happens to the bits below it?
5. What single operation would leave only that bit?
6. How do you turn that single bit into a position?

## Traps

- **Reading from the wrong end.** Ask which end of the binary string the count starts from. Let them run `five`.
- **Stopping the scan too early.** Ask how far a set bit can sit from position 1 when the input is large. Let them run `bit-seventeen-trap`.
- **Off-by-one in the count.** Ask what position the least significant bit has. Let them run `one`.

## Prerequisites

- Binary numbers and what a bit is.
- Shifting bits and bitwise AND.
- Two's complement, at least informally.
