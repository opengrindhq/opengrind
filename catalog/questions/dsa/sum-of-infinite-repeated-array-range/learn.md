## Pattern

Answer many range sums on a periodic array by counting whole copies and handling the leftover once.

## Key insight

The sum of the infinite array up to position x is the number of whole copies before x, times the sum of one copy, plus the sum of the leftover positions. One running total over a single copy gives the leftover part in constant time, so each query becomes a difference of two such sums.

## Questions that lead there

1. How long is one copy, and what is the sum of one copy?
2. For a range of 1000 positions, how many whole copies does it cover? Would you rather loop over 1000 positions or do a division?
3. Once the whole copies are removed, which positions are left over, and where do they start in the array?
4. Can you describe the sum from position 1 up to any x with two numbers?
5. Subtract two such sums. What does the result cover?

## Traps

- **Starting the leftover at the first element.** Ask: where does the leftover begin in the array? Let them run `offset-start-trap`.
- **Forgetting the modulus.** Ask what the largest answer could be. Let them run `no-modulo-trap`.
- **Off by one on the position.** Ask which index holds position 1. Let them run `far-positions`.

## Prerequisites

- Running totals over an array.
- Integer division and remainder.
- Modular arithmetic on large sums.
