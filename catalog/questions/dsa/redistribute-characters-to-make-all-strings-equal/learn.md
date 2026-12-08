## Pattern

Deciding whether a pool of items can be shared out evenly, by counting each kind of item.

## Key insight

Moving a letter never changes how many of that letter exist. When all the words match, every letter has been shared out into equal parts, one part per word. So each letter's total must divide evenly by the number of words, and when it does, the moves are always possible.

## Questions that lead there

1. Do the moves ever change how many of a given letter there are?
2. If the words end up identical, how many copies of a letter does each word hold?
3. Take a letter that appears five times across three words. Can each word get the same number of it?
4. Does the total number of letters tell you about each letter?
5. What would you check for each letter, and what can you do with the results?

## Traps

- **Checking the total length.** Ask whether one letter can be left over while the total still splits evenly. Let them run `length-trap`.
- **Checking for at least one copy per word.** Ask whether three copies of a letter can be split between two words. Let them run `at-least-trap`.

## Prerequisites

- Counting items with a table keyed by letter.
- Divisibility: a number splits evenly into n equal parts only when it is a multiple of n.
