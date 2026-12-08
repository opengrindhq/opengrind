## Pattern

Powers of a base, read in binary, plus one extra check on where the bits sit.

## Key insight

Four is two squared. A power of four is a power of two whose single one-bit sits at an even position, counting from zero. The powers of two alone are not enough, so the position check is what separates the two families.

## Questions that lead there

1. Write the powers of four in binary. What do they have in common?
2. Write the powers of two in binary. Which of those are also powers of four?
3. In a power of four, which bit position holds the one?
4. How can you check the position of a single bit without a loop?

## Traps

- **Accepting every power of two.** Ask: "Is every power of two also a power of four?" Let them run `two-itself`.
- **Checking only divisibility by four.** Ask what four dividing twelve tells you. Let them run `twelve`.
- **Forgetting the top of the range.** Ask how large the biggest power of four under the limit is. Let them run `top-power`.

## Prerequisites

- Binary digits and the bitwise AND.
- Why subtracting one from a power of two changes its single set bit.
