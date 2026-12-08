## Pattern

Bitwise greedy construction prioritizing higher powers of two.

## Key insight

To make `x ^ num1` as small as possible, set bits should align with set bits of `num1` at high positions to cancel large powers of two. When extra set bits are needed beyond what `num1` can absorb, they should be assigned to the lowest available positions to add the smallest possible values.

## Questions that lead there

1. How does setting a bit in `x` affect the bitwise XOR result when `num1` has a 1 versus a 0 at that same position?
2. Which bit positions have the largest influence on the numerical value of `x ^ num1`?
3. If you have fewer set bits than `num1`, which 1s in `num1` should you cancel?
4. If you have more set bits than `num1`, where should the remaining 1s be placed?

## Traps

- **Matching set bits starting from the lowest bit.** Starting from bit 0 leaves the largest powers of two uncancelled in the XOR result. Check `msb-priority-trap`.
- **Placing surplus bits at high vacant positions.** Any set bit placed where num1 has a 0 adds a positive power of two to the XOR output, so extra bits must be placed as low as possible. Check `extra-bits-placement-trap`.
- **Assuming num1 and num2 have the same number of set bits.** When num2 has more set bits, x needs bits beyond those of num1. Check `single-bit-num1-num2-has-more`.

## Prerequisites

- Bitwise operations (AND, OR, XOR, shifts).
- Counting set bits (popcount).
