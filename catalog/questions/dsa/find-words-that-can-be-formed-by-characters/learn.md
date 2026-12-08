## Pattern

Count what you have, count what each item needs, and compare the two.

## Key insight

A word can be spelled from `chars` exactly when, for every letter, the word needs no more copies than `chars` holds. Checking that letter by letter, with counts, handles repeats and spare letters together.

## Questions that lead there

1. Take one word. What has to be true of `chars` for that word to be spelled from it?
2. Does a word with two l's need two l's in `chars`, or one?
3. Does a spare letter in `chars` stop a word from being spelled?
4. How often do you have to count the letters in `chars`?
5. For one word, what do you compare against the counts from `chars`?

## Traps

- **Repeats.** Ask: "How many l's does hello need, and how many does chars have?" Let them run `repeat-letter-trap`.
- **Spare letters.** Ask: "Does the word have to use every letter in chars?" Let them run `extra-letters-trap`.
- **Shared letters.** Ask: "If the first word uses the letters, what is left for the second?" Let them run `letters-reset-per-word`.

## Prerequisites

- Lists and strings.
- Counting items with a dictionary or an array indexed by letter.
