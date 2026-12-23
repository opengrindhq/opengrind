## Pattern

A lookup table for each direction, to check that pairs match one to one.

## Key insight

A pair can break the rules in two ways: a letter of s gets a second partner, or a letter of t comes from two letters of s. One table catches only the first. A table from t back to s catches the other.

## Questions that lead there

1. Show `question`. What does each position tell you about the renaming?
2. Can one pair be wrong all by itself? What makes it wrong?
3. When a letter of s comes back, what must be true? What would you write down to check that quickly?
4. Is that enough? Show `one-way`, then step through it. Which two entries break the rules at the end?
5. What question can't that table answer without a search? What would you keep to answer it?
6. Show `two-way`, then step through it. Which table objects, and why does the other one stay silent?
7. Does the first table still matter? Show `changed-partner` and step to the second pair.
8. What if a letter stands for itself, or appears in both strings? Show `all-agree`, then step through it.
9. How large can the tables get for 50,000 letters?

## Traps

- **Only one direction.** Ask what happens when two letters of s become the same letter. Let them run `two-to-one-trap`.
- **Counting letters instead of pairing them.** Ask whether equal counts say which letter becomes which. Let them run `shape-trap`.
- **One shared table for both directions.** Ask whether a letter can be renamed while another letter takes its place. Let them run `chain-rename`.
- **Refusing a letter that stays the same.** Ask whether a letter may stand for itself. Let them run `identity-trap`.

## Prerequisites

- Strings, indexed by position.
- Lookup tables (hash maps): writing down a value for a key and reading it back.
