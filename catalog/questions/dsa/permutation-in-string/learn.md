## Pattern

A sliding window of fixed length, where what counts is the letters inside it and not their order.

## Key insight

When the block moves one place, one letter comes in and one goes out. So its tally is updated in constant time, and equal tallies mean a match.

## Questions that lead there

1. Show `question`. How long must a matching block be?
2. How many blocks of that length does `s2` have?
3. How can you compare a block with `s1` when the order may differ? Show `sort-blocks`, then step through it.
4. Look at two rows of its grid, one under the other. Which letters did we read again?
5. Is there something simpler than the sorted letters that also ignores order?
6. When the block moves one place, which counts change? Show `slide`, then step through it.
7. Its first full block has both letters of `s1`. Why isn't it a match?
8. What happens to the tally when the letter coming in is the same as the one going out?
9. Does the time to compare two tallies grow with the strings?
10. What if every letter of `s1` is in `s2`, but far apart? Show `apart`, then step through it.

## Traps

- **Checking only that each letter is there.** Ask: "If s1 has two of a letter, is a block with one of them a match?" Let them run `letters-only`.
- **Letting the block grow.** Ask: "Must the match be exactly as long as s1?" Let them run `extra-letters`.
- **Skipping the last block.** Ask: "Can the match be the final letters of s2?" Let them run `match-at-end`.
- **Taking out the wrong letter.** The letter to take out sits just before the block's new start, not at it. Ask them to name both positions for one move.
- **s1 longer than s2.** Ask how many blocks there are then. Let them run `pattern-longer`.

## Prerequisites

- Counting letters with an array or a map.
- Two indices that move through a string together.
- Comparing two tallies for equality.
