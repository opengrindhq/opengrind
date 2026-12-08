## Pattern

Compare two strings position by position, then decide what a single swap can explain.

## Key insight

A swap changes exactly two positions. So if the strings differ, the differences must be exactly two positions, and the letters must cross over. If the strings already match, the only swap that helps is one that swaps two equal letters, which needs a letter that appears twice.

## Questions that lead there

1. What happens to a string when you swap two positions that hold the same letter?
2. Which positions can change when you swap two positions? How many can differ afterwards?
3. If there are three positions that differ, can one swap fix them all?
4. For two differing positions, what must be true of the letters for the swap to work?
5. What extra fact do you need when the two strings are already equal?

## Traps

- **Equal strings with no repeated letter.** Ask whether any swap can change the string. Let them run `equal-distinct-trap`.
- **Two differences that don't cross.** Ask what the letters at those positions look like after the swap. Let them run `unmatched-pair-trap`.

## Prerequisites

- Comparing two strings index by index.
- Sets or counts of letters.
