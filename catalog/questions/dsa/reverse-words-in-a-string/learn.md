## Pattern

Cut a string into words, then write the words back in a new order.

## Key insight

Only the spaces need care. Treat a run of spaces as one gap, copy only whole words, and let the join write the spaces of the answer.

## Questions that lead there

1. Show `question`. Which spaces of the string are still in the answer, and where do the others go?
2. Which word must the answer start with? From which end would you find that word first?
3. Standing on a letter at the right end, how do you know where its word starts?
4. What should the list of words hold after a space is read? Show `scan`, then step through it.
5. Why does the list need no reversing at the end of that scan?
6. Many languages can cut a string at spaces. What is left between two spaces in a row, if you cut at both? Show `cuts` up to the pieces.
7. How should the cut treat a wide gap so that only words are left? Now show the rest of `cuts`.
8. Both ways read the string a fixed number of times. What takes the extra space?

## Traps

- **Splitting on one space.** Ask what lies between two spaces in a row. Let them run `trap-double-space`.
- **Losing the first letter.** Ask whether the scan ever reads position 0. Let them run `trap-first-letter`.
- **Copying the spaces at the end.** Ask what the answer starts with when the string ends in spaces. Let them run `trap-tail-gap`.

## Prerequisites

- Strings as sequences of characters, and positions in them.
- Loops that walk a string from either end.
- Lists, and joining a list of strings into one.
