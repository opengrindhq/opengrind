## Pattern

A single pass that keeps two running values, one for the least and one for the greatest.

## Key insight

Every element only needs comparing with the least and greatest seen so far. Both running values start at the first element, so they always hold real values from the array.

## Questions that lead there

1. To find the largest value, do you need to look at every element?
2. Does the order of the elements change the answer?
3. What must you remember after reading each element?
4. What value should the remembered least start with?
5. If the greatest starts at zero, what happens when every number is negative?

## Traps

- **Starting at zero.** Ask what happens when every number is below zero, and when every number is above zero. Let them run `all-negative` and `rising`.
- **Skipping the first element.** Ask which elements the least was compared against. Let them run `min-first-trap`.
- **A type that is too small for the sum.** Ask how large the sum can get. It can reach 2000000000, which fits a 32-bit int but not a 16-bit one. Let them run `big-values`.

## Prerequisites

- Reading an array in a loop.
- Comparing two values and keeping the smaller or the larger.
