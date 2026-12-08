## Pattern

Sum over all subsets, but change the question. Ask what happens to one bit position across every subset, instead of building each subset's total.

## Key insight

A bit is set in a subset's XOR total when an odd number of the chosen elements carry it. For any bit that some element carries, exactly half of the subsets have an odd count. So each such bit adds its value times half the subsets, and the bits can be read straight from the OR of the list.

## Questions that lead there

1. How many subsets does a list of n elements have?
2. For one bit, which subsets set it in their XOR total?
3. If you add or remove one particular element from a subset, what happens to that bit?
4. So how many subsets set that bit, out of all of them?
5. Which bits matter for the whole sum, and how can you collect them in one value?

## Traps

- **Only the full list.** Ask how many subsets there are, and whether the full list is the only one counted. Let them run `whole-set-trap`.
- **OR instead of XOR.** Ask what the XOR of 3 and 1 is, and whether OR gives the same value. Let them run `or-not-xor-trap`.

## Prerequisites

- Bitwise XOR and OR.
- Counting subsets with a bit mask.
