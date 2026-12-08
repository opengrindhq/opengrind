## Pattern

Two lists that differ by one block in the middle. Match them inward from both ends and see whether the matches cover the shorter one.

## Key insight

The shorter sentence must start with the same words as the longer one and end with the same words. Anything the longer sentence adds has to sit between those two stretches, with nothing missing from the shorter sentence.

## Questions that lead there

1. Which sentence is the base, and what is the other one made of?
2. Where in the longer sentence can the extra words sit?
3. What must be true of the words before that place, and the words after it?
4. How far do the two sentences agree when read from the left?
5. How far do they agree when read from the right?
6. Do the two stretches overlap, and does the shorter sentence need both?

## Traps

- **Requiring the extra words at the end.** Ask: "Where can the inserted words sit?" Let them run `insert-in-middle`.
- **Comparing letters instead of words.** Ask: "Can an inserted run start in the middle of a word?" Let them run `glued-insert`.

## Prerequisites

- Splitting a string on spaces.
- Comparing two lists from either end.
