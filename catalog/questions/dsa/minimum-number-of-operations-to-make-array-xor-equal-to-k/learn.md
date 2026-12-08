## Pattern

Fold everything into one value, then count what is wrong with it.

## Key insight

One flip changes exactly one bit of the XOR of the whole array, and we can pick which bit. So the answer is the number of bit positions where the array's XOR and k disagree.

## Questions that lead there

1. If you flip one bit of one element, what happens to the XOR of the whole array?
2. Does it matter which element you flip?
3. What is the XOR of the whole array, as a single number? How does it compare with k?
4. Which bit positions disagree? What does each one cost?
5. Can one flip ever fix two of them?

## Traps

- **Ignoring the array.** Ask: "If the array already XORs to k, what should the answer be?" Let them run `already-equal`.
- **Assuming one flip is enough.** Ask: "How many bits can one flip change?" Let them run `two-bits-off`.
- **Aiming at zero.** Ask: "What should the XOR become?" Let them run `popcount-of-xor-not-x`.

## Prerequisites

- XOR and its properties (a value XORed with itself is zero).
- Bits of an integer, and counting the set ones.
