## Pattern

Turn the input into one exact fraction, then remove the common factor from its top and bottom.

## Key insight

The whole part and the eight digits make one exact top number over 10 to the eighth. Any factor the top and bottom share can be cancelled without changing the value. Cancelling the largest shared factor leaves the simplest form, and a fast way to find that factor is the Euclidean method.

## Questions that lead there

1. How many digits follow the point, and what power of ten does that make the bottom?
2. What number does the whole part contribute to the top?
3. Could a smaller pair of whole numbers name the same ratio?
4. If a number divides both the top and the bottom, what happens when you divide by it?
5. How do you find the largest such number quickly, without trying every candidate?

## Traps

- **Stripping shared zeros.** Ask whether a 5 shared by the top and bottom would ever be removed by dividing by ten. Let them run `half-trap`.
- **Dropping the whole part.** Ask what the integer digits add to the value. Let them run `three-quarters-trap`.
- **Forgetting the scale.** Ask why the whole part is multiplied by a power of ten before adding the digits. Let them run `scale-trap`.

## Prerequisites

- Integer division and remainders.
- The idea that a fraction and its multiples are equal.
- The Euclidean method for finding a shared factor, at least informally.
