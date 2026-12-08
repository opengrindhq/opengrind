## Pattern

Enumerate every contiguous piece of a sequence. A piece is defined by a start and an end, so nested loops over those two positions produce all of them.

## Key insight

Each pair of positions with the start before the end gives exactly one substring, and each one is listed once per place it occupies. The output is the work, so writing it out is the answer.

## Questions that lead there

1. How many substrings does `cab` have? List them with their start positions.
2. What two numbers define one substring?
3. Which loop order gives you each start with all its ends?
4. Does a piece that spells a word already in the list belong in the answer again?
5. Should the empty piece appear?
6. How many substrings does a string of a million letters have?

## Traps

- **Dropping repeats.** Ask: "If the word aaa has three single letters, how many times should the single letter a appear?" Let them run `all-same-letter`.
- **Missing the last letter.** Ask whether the last letter can end a substring when it is also the start of one. Let them run `two-letters`.
- **Empty string.** Ask what an empty string gives, and whether an empty piece is a substring. Let them run `empty-text`.

## Prerequisites

- Nested loops over positions.
- Slicing a string between two positions.
