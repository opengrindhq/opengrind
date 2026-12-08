## Pattern

One pass that fixes each blank using only what is already settled around it.

## Key insight

A question mark has two neighbours, so only two letters are ruled out. A third letter always fits. Fill the marks in order, and each choice only has to match the letter before it and the letter after it.

## Questions that lead there

1. How many letters are ruled out for one question mark, by its neighbours?
2. How many letters are there to choose from in total?
3. What if the letter after the mark is a question mark, which hasn't been chosen yet?
4. Does a choice you make for one mark ever force you to change an earlier one?
5. Which letters would you never need, and why is that safe?

## Traps

- **Only looking left.** Ask: "What can the letter after the mark be?" Let them run `left-only-trap`.
- **Only using a and b.** Ask what happens when both neighbours are a and b. Let them run `forced-c`.
- **Reading neighbours from the original string.** Ask what the character before the second of two marks is, once the first is filled. Let them run `two-marks`.

## Prerequisites

- Walking a string by index.
- Checking the neighbours of an element.
