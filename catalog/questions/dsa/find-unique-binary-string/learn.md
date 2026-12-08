## Pattern

Build the answer one position at a time, so that each given string is ruled out by a single bit of the answer.

## Key insight

A string can only be the answer if it matches every bit of the answer. If the answer differs from the i-th string at position i, the i-th string is ruled out. Doing that for every i at once gives an answer that matches none of them.

## Questions that lead there

1. How many strings of length n exist, and how many are taken? What does that say about how many are free?
2. Could you find a free string by trying values in order? How many tries could it take in the worst case?
3. Take the string at index 0. Which single bit of the answer would make the answer differ from it?
4. Now do the same for the string at index 1. Does changing that bit undo the first change?
5. Which bit of the answer does each string decide? Does that bit depend on the others?

## Traps

- **Copying the diagonal.** Ask: "If the answer copies bit i of string i, does it still match that string?" Let them run `two-diagonal-hit`.
- **Fixing the all-zero string.** Ask what happens when the list already holds it. Let them run `three-zero-present`.

## Prerequisites

- Binary strings and indexing into them.
- Sets, for checking whether a string is taken.
- The pigeonhole idea: more places than things to place means one place is free.
