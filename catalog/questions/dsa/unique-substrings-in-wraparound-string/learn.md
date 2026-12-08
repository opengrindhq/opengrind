## Pattern

Scan once, and for each ending letter remember the longest valid run that ends there.

## Key insight

A valid piece is fixed by its last letter and its length. So for each letter, the valid pieces ending there are exactly the lengths up to the longest run ending with that letter. Add the 26 longest runs.

## Questions that lead there

1. Which pieces of "abc" are valid, and how many of them end in c?
2. If the same piece appears twice in the input, how many times should it be counted in the answer?
3. Two runs end with the same letter. Which one tells you more about the pieces ending there?
4. How does a run continue across z and a?
5. Why can you keep only one number per letter instead of every piece?

## Traps

- **Counting every occurrence.** Ask: "Does abc appear once or twice in abcabc, and does the answer count it twice?" Let them run `repeats-trap`.
- **Overwriting the best run.** Ask: "After a later, shorter run ends on c, which pieces ending on c are still valid?" Let them run `overwrite-trap`.

## Prerequisites

- Reading a string once while keeping a running count.
- Modular arithmetic, so that z followed by a counts as one step.
