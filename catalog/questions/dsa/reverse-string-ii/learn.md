## Pattern

Work through the input one block at a time, and inside each block reverse a stretch with a pair of pointers that move toward each other.

## Key insight

Each block is independent. A block's flipped stretch is its first k letters, so the work for one block never touches another. Swapping from both ends of that stretch flips it in place, one pair at a time.

## Questions that lead there

1. Which letters in one block change position, and which stay put?
2. How many blocks are there for a string of ten thousand letters with k equal to 3?
3. What is the last block's length, and what should happen to it when that length is smaller than k?
4. To flip a stretch without copying it, which two letters can you swap first?
5. After the first swap, where should each pointer go next?

## Traps

- **Skipping the short tail.** Ask what happens to the last letters when fewer than k are left. Let them run `short-tail-trap`.
- **Flipping every chunk.** Ask whether the letters in the second half of a block should move. Let them run `chunk-trap`.
- **Flipping the whole block.** Ask how many letters the rule says to flip. Let them run `whole-block-trap`.

## Prerequisites

- Indexing into a string or array, and slicing by position.
- Two pointers that move toward each other while swapping.
