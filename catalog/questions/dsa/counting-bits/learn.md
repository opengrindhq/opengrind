## Pattern

Build an answer for every number in a range, reusing the answers for smaller numbers.

## Key insight

Shifting a number right removes its lowest bit and leaves the rest unchanged. So its count of 1 bits is the count for the shifted number, plus that one bit.

## Questions that lead there

1. What does the binary form of a number look like after shifting it right once?
2. Which bit does a shift remove, and does it change the count of the others?
3. Is the answer for the shifted number already known when you reach the current number?
4. How do you find the lowest bit of a number?
5. Does the answer for 0 need any special handling?

## Traps

- **Counting only odd steps.** Going from one number to the next can clear several 1 bits. Let them run `four`.
- **Leaving out zero.** The answer starts at index 0, which has no 1 bits. Let them run `zero-only`.

## Prerequisites

- Binary digits and shifting bits.
- Filling an array in order, reusing earlier entries.
