## Pattern

Each item carries its own destination. Write it there directly.

## Key insight

The list gives each letter's new position, so a letter can be placed without finding it or sorting for it. One write per letter builds the whole result.

## Questions that lead there

1. For one letter, which two things do you know: where it is and where it goes?
2. Does the list tell you where a letter goes, or where a position's letter comes from?
3. If you know where a letter goes, do you need to search for it?
4. What could you use as a result to put each letter into place with one step?
5. What happens to letters that move in a cycle, if you swap them one pass at a time?

## Traps

- **Reading the list the wrong way.** Ask: "Does the letter go to indices[i], or does position i take its letter from indices[i]?" Let them run `three-cycle`.
- **Swapping once.** Ask: "After one swap, is the letter you moved where it belongs?" Let them run `rotated-word`.

## Prerequisites

- Strings and lists, and how to build a string from a list.
- Reading an array of indices as a mapping.
- The cost of sorting compared with a single pass.
