## Pattern

Count the different rows by choosing which tiles to use, then counting the orders of each choice.

## Key insight

Identical letters are the only source of repeats. Fix how many of each letter a row uses, and the number of different rows for that choice is a single formula: the length's factorial, divided by the factorial of each letter's count.

## Questions that lead there

1. How many rows can you make from one tile? From two different tiles?
2. Two tiles with the same letter: if you swap them, does the row change?
3. A row may use fewer tiles than you have. How do you count the shorter rows?
4. For a given set of letters used, how many distinct orders are there?
5. How many sets of letter counts are there, and how would you list them?

## Traps

- **Counting swapped identical tiles twice.** Ask: "Do the two Q tiles give different rows when swapped?" Let them run `same-letter-trap`.
- **Dividing by a count instead of its factorial.** Ask: "What is 3 factorial, and what is 3?" Let them run `triple-letter-trap`.
- **Counting only full rows.** Ask: "Can you make a row with one tile?" Let them run `full-length-trap`.

## Prerequisites

- Factorials and simple counting of orderings.
- Recursion or nested loops over a small set of choices.
