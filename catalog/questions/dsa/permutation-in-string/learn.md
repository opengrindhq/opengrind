## Pattern

A block of fixed length that slides along a string, where what matters is the letters inside the block and not their order.

## Key insight

Two blocks have the same letters when their tallies match. Sliding a block changes only two letters, so the tally can be updated in constant time instead of being rebuilt for every block.

## Questions that lead there

1. What must a match look like in length? Is it the same length as the first string?
2. How many blocks of that length does the second string have?
3. When a block moves one place to the right, which letters change?
4. How can you tell that two blocks have the same letters without comparing their order?
5. Why does a tally of 26 slots make each comparison constant time?
6. What goes wrong if the block is allowed to grow?

## Traps

- **Checking that each letter is present.** Ask: "If the first string has two a letters, does a block with only one a count?" Let them run `letters-only`.
- **Letting the block grow.** Ask: "Must the match be exactly as long as the first string?" Let them run `extra-letters`.
- **Skipping the last block.** Ask: "Can the match be the final letters of the second string?" Let them run `match-at-end`.

## Prerequisites

- Counting letters with an array or a map.
- Two indices that move through a string together.
- Comparing two counts for equality.
