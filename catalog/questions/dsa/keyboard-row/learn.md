## Pattern

Label each item with its group, then check that all the labels in an item agree.

## Key insight

Once every letter has a row number, a word fits on one row exactly when its letters share a single row number. That is one check per letter, with no searching of the rows for each word.

## Questions that lead there

1. Which row does each letter belong to?
2. What must be true of every letter in a word that is typed on one row?
3. Is searching the rows for each letter the cheapest way to answer that?
4. How should a capital letter be treated?
5. Which letters of a word must you look at to be sure?

## Traps

- **Forgetting capitals.** Ask whether a capital letter and its lower-case form should count as different. Let them run `upper-words`.
- **Checking only the ends.** Ask what a middle letter could be doing. Let them run `first-last-trap`.

## Prerequisites

- Strings and looping over their letters.
- Lookup tables, such as a dictionary or an array indexed by letter.
- Converting letters to lower case.
