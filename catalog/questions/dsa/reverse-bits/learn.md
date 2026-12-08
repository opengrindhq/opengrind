## Pattern

Read the bits of a fixed-width number one at a time, or move them in groups, and place each one at its mirror position.

## Key insight

The width is fixed at 32, so every bit has exactly one mirror position, and the mirror of position `p` is `31 - p`. Once you move each bit there, the whole job takes a constant number of steps. Counting leading zeros is what makes the width matter: a small number still has 32 bit positions to fill.

## Questions that lead there

1. How many bits does the input have, even when most of them are zero?
2. Where should the lowest bit go in the answer?
3. If you read bits from the bottom, where do you put each one in the answer?
4. Does the loop need to stop at the highest set bit, or at a fixed count?
5. Could you move 16 bits at once? What about 8, 4, 2 and 1?

## Traps

- **Stopping at the highest set bit.** Ask how many digits the answer has when the input is 1. Let them run `one-bit`.
- **Dropping the top bit.** Ask what happens to bit 31 of the input. Let them run `top-bit-only`.
- **Going the wrong way.** Ask where the lowest bit ends up. Check it with `low-odd`.

## Prerequisites

- Binary digits and place values.
- Shifts and bitwise AND, OR.
- Masks that pick out a group of bits.
