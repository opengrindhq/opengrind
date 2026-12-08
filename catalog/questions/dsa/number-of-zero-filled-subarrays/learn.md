## Pattern

Linear scan with running streak accumulator.

## Key insight

A contiguous block of k zeros contains k * (k + 1) / 2 subarrays. Instead of identifying block boundaries, an online scan adds the current streak length directly to the answer on each zero, naturally accumulating all valid subarrays ending at that position.

## Questions that lead there

1. How many subarrays can be formed from an array of 3 zeros?
2. When you add a 4th zero to that block, how many new zero-filled subarrays are created?
3. What is the relation between the streak length at index i and the number of new valid subarrays ending at index i?
4. How large can the total answer become if all 100,000 elements are zero?
5. Does using an accumulator per element eliminate the need to handle trailing zeros separately?

## Traps

- **Missing trailing zeros with block formulas.** Calculating blocks only when hitting a non-zero element drops the last block, failing `trailing-zeros-trap`.
- **Counting only single-element zeros.** Forgetting subarrays of length two or greater fails `two-zeros`.
- **Integer overflow.** With 100,000 zeros the answer exceeds 5 billion, overflowing 32-bit signed integers on `large-all-zeros`.
- **Not resetting the streak at a non-zero.** The second block then keeps counting from the first block's length, and `separated-blocks` gives 15 instead of 9.
- **Treating negatives like zeros.** Testing `x <= 0` instead of `x == 0` fails `negative-with-zeros`.

## Prerequisites

- Arithmetic series formula n * (n + 1) / 2.
- 64-bit integer types (long in Java, long long in C++).
