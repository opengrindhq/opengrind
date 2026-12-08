## Pattern

Halve a sorted range with one check at a time, keeping the part that must hold the answer.

## Key insight

Once the array is sorted, the values greater than `x` form one block at the end. One comparison at the middle tells you which side of that boundary you are on, so each step throws away half the range.

## Questions that lead there

1. If the middle value is at most `x`, can the answer be at or before the middle?
2. If the middle value is greater than `x`, can the answer be after the middle?
3. How many checks does it take to shrink a range of 100,000 to nothing this way?
4. When nothing is greater than `x`, which index should you return?
5. What changes if `x` appears several times?

## Traps

- **Stopping at the first copy of x.** Ask: "Where does the block of values greater than x actually start?" Let them run `duplicate-target`.
- **Returning the last index.** Ask: "What is the answer when no value is greater than x?" Let them run `none-greater`.

## Prerequisites

- Reading a sorted array.
- Integer division for the middle index.
- A loop that ends when a range is empty.
