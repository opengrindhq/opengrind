## Pattern

Cut a string into pieces, then check each piece with two indices moving toward the middle.

## Key insight

A word reads the same both ways exactly when each outer pair of letters matches. So you can stop at the first mismatch, and you never need a reversed copy.

## Questions that lead there

1. How will you tell where one word ends when there can be several spaces in a row?
2. What does the piece between two spaces contain?
3. Does a word with one letter read the same both ways?
4. If the first and last letters match, what should you check next?
5. Can you stop early when a pair doesn't match?
6. What does matching every pair tell you about the whole word?

## Traps

- **Counting empty pieces.** Ask what the piece between two spaces contains. Let them run `double-space-trap`.
- **Comparing letter case.** Ask whether Noon and noon are the same word here. Let them run `case-trap`.
- **Skipping single letters.** Ask how many pairs a one-letter word has. Let them run `single-letters`.
- **Blank input.** A string of only spaces has no words. Let them run `blank-only`.

## Prerequisites

- Reading a string one character at a time.
- Two indices moving toward each other.
