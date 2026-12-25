## Pattern

Fix a start, grow the substring one letter at a time, and keep the letter counts as you go. This is counting with a running frequency array.

## Key insight

A substring and the one a letter longer differ in a single count. So keep the counts and add one letter, instead of counting again. Only letters that are present can be the least common.

## Questions that lead there

1. Show `question`. What is the beauty of the marked substring, and why?
2. What is the beauty of a single letter? Of a run of one repeated letter?
3. How would you add up every beauty with no cleverness at all? Show `recount`, then step through its first row.
4. What do the orange letters tell you about that work?
5. Go one cell to the right in the grid. Which counts change, and by how much?
6. So what can you keep, and when must you start the counts again? Show `grow`, then step through it.
7. At the second step the row of b is empty. Why is the smallest count not zero there?
8. How many cells does the grid have for 500 letters, and how many counts do you read at each?

## Traps

- **Counting absent letters.** Ask: "What count does a letter have when it isn't in the substring?" Let them run `two-letters`.
- **Stopping one letter short.** Ask which substrings end at the last letter. Let them run `end-trap`.
- **Keeping the counts from the last start.** Ask what is still in the counts when a new row of the grid begins. Let them run `banana`.

## Prerequisites

- Nested loops over the start and end of a range.
- Keeping a count per letter in an array.
