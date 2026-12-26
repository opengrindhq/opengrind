## Pattern

Bit manipulation: a number and its negative share exactly one set bit, the rightmost.

## Key insight

A computer makes `-n` by flipping every bit of `n` and adding 1. The carry turns the ones on the right back into zeros and stops at the rightmost set bit. So the bits to its left are opposite in `n` and `-n`, and those to its right are zeros in both. `n & -n` keeps only that bit, and its length in binary, the bit length, is the position.

## Questions that lead there

1. Show `question`. Where do we start counting positions, and which bit are we after?
2. How would you find it by looking at one bit at a time? Show `scan`, then step through it.
3. In `scan`, how do we know no set bit was shifted away?
4. What if we looked at 16 positions and gave up? Show `too-short`, then step through it.
5. Suppose we AND `n` with a second number and want only the rightmost set bit left. What must that number hold at each position?
6. Show `survivor` and take the first step. What did flipping do to the purple bit, and to the zeros on its right?
7. Take the second step. Where does the carry stop, and why there?
8. Take the third step. Why can't a bit to the left of the purple one survive the AND?
9. Take the last step. Why is the bit length of what is left the position?
10. What if we took the bit length of `n` itself? Show `wrong-end`, then step through it.

## Traps

- **Counting from the wrong end.** Ask which set bit the bit length of the number ends at. Let them run `five`.
- **Giving up too early.** Ask how far left the rightmost set bit can be when the number is large. Let them run `bit-seventeen-trap`.
- **Counting positions from 0.** Ask which position the last bit has. Let them run `one`.
- **Clearing the bit instead of keeping it.** Ask what is left of 12 after an AND with 11. Let them run `example-1`.

## Prerequisites

- Binary numbers, and what a set bit is.
- Shifting right, and bitwise AND.
- Adding 1 in binary, with a carry.
