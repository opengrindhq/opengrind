## Pattern

In a sorted array, a value that is common enough must show up as a long unbroken block. Look for that block.

## Key insight

Equal values sit side by side in a sorted array. A value with more than a quarter of the entries must fill a block of consecutive positions of a known length. Checking every block of that length, and comparing its two ends, finds it in one pass.

## Questions that lead there

1. Where do the copies of one value sit in a sorted array?
2. If a value fills more than a quarter of the array, how many positions in a row must it fill?
3. What do you know about a stretch of the array whose first and last entries are equal?
4. How many starting positions do you need to try?
5. Would checking only the middle position ever be enough?

## Traps

- **Taking the middle.** Ask whether the answer must cover the middle position. Let them run `middle-trap`.
- **Exactly a quarter.** Ask whether a value with exactly a quarter of the copies qualifies. Let them run `quarter-exact`.

## Prerequisites

- Sorted arrays, and what non-decreasing means.
- Looping over fixed-length blocks of an array.
- Integer division.
