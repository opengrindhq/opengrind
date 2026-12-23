## Pattern

Counting in blocks. When a list is in order and splits into equal blocks, one division says which block holds a position.

## Key insight

Arrangements that start with the same digit sit together, and all these blocks are the same size. Divide the number of arrangements to skip by that size. The quotient picks the digit, and the remainder is what is still to skip inside its block.

## Questions that lead there

1. Show `question`. What does position 5 hold, and how did you find it?
2. How would you find position `k` with no cleverness at all? How do you make sure the arrangements come out in order?
3. Would swapping digits in place do? Show `swap-listing`, then step through it.
4. Do we need to keep the whole list? Show `one-at-a-time`, then step through it. How many steps is that for nine digits and the last position?
5. How many arrangements come before position `k`?
6. Take four digits. How many arrangements start with 1? With 2? With 3?
7. Show `skip-blocks` at its start. We want position 16. How many rows can we pass whole?
8. Take the first step. What is left to skip, and which digits are still free?
9. How big is a block now? Step through the rest, saying the division before each step.
10. Why is nothing left to skip when one digit remains?

## Traps

- **Dividing k instead of k - 1.** Ask how many arrangements come before position 1. Let them run `last-of-three`: the index falls outside the digits.
- **Making the list by swaps.** Ask whether the listing comes out in order. Let them run `last-of-three`.
- **Wrong block size.** With m digits free, a block holds (m - 1)!, not m!. Ask how many arrangements share a first digit. Let them run `fourth-of-three`.
- **Keeping used digits in the list.** The index counts only the free digits. Ask what index 1 means in `example-4` once 3 is used.

## Prerequisites

- Division with a remainder.
- Factorials, and why `n` digits have `n!` arrangements.
- Removing an item from a list by its index.
