## Pattern

Compare two strings from the end, with one position per string, skipping the characters that a later marker erases.

## Key insight

A # erases only the letters to its left. So if you read from the right, every # is seen before the letters it erases. A count of pending # tells you which letters to skip, and nothing else needs storing.

## Questions that lead there

1. What does a # do to the letter just before it?
2. What happens to two # in a row? Which letters do they erase?
3. If you read from the left, when do you learn that a letter is gone?
4. If you read from the right, when do you learn that a letter is gone?
5. Once you have the next surviving letter from each string, what is left to check?

## Traps

- **Stacked backspaces.** Ask how many letters a run of two # erases. Let them run `stacked-backspaces`.
- **Erasing only the marks.** Ask what happens to the letter before a #. Let them run `letters-erased-trap`.

## Prerequisites

- Indexing into a string, and moving an index backwards.
- Keeping a count while you scan.
