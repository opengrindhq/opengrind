## Pattern

Clean the input first, then work out the block boundaries from one end.

## Key insight

Only the first block is allowed to be short. If you count from the right end, every block but the last one you cut is a full block of `k`, and the block left at the front is whatever remains. Counting from the left would push the short block to the end.

## Questions that lead there

1. Once the dashes are gone, how many characters are there? Try 6 and 7 with groups of 3.
2. Which block is allowed to be shorter?
3. If you start cutting at the left, where does the short block end up?
4. If you start cutting at the right, which block is the leftover?
5. What is the leftover block's length in terms of the total and k?
6. How do you put the blocks back in the right order?

## Traps

- **Cutting from the left.** Ask: "In abcde with k 2, which block is short?" Let them run `left-first-trap`.
- **An empty first block.** Ask: "When the length is a multiple of k, does the first block exist at all?" Let them run `exact-multiple`.
- **Forgetting to uppercase.** Ask: "Do the lowercase letters in the input come out as uppercase, and what happens to the digits?" Let them run `mixed-case`.

## Prerequisites

- Strings: removing characters, changing case, slicing.
- Integer division and the remainder, to find the length of the first block.
