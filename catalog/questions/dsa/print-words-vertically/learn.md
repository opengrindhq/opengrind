## Pattern

Transpose with padding: read words of different lengths across instead of along, with a filler where a word has ended.

## Key insight

Every row takes exactly one character from every word, a letter or a space. So a letter's place in the row is always its word's column.

## Questions that lead there

1. Show `question`. Which letters make up the top row? Where in each word do they come from?
2. How many rows are there? Which word decides that?
3. For one row, what do you read from each word?
4. What would you do when a word has no letter there? If they say skip it, show `letters-slide`, then step through it.
5. The third row came out right even though a word was skipped. Why?
6. Which column did the last letter land in, and which did it need? What was missing?
7. So what should a word that has ended put in the row? Show `hold-the-column`, then step through it.
8. In the last row, one space stays and one is cut. What is the difference?
9. How many characters does the code look at in total?

## Traps

- **Skipping a word that has ended.** The letters after it slide left. Let them run `shorter-first`.
- **Trimming both ends.** The space in front of a letter holds its column. Ask what the last row becomes, then let them run `example-3`.
- **Not trimming at all.** A short last word leaves a space at the end of a row. Let them run `trailing-gap`.
- **Counting rows from the first word.** Ask what happens when a later word is longer. Let them run `example-2`.
- **Making one row for each word.** Words are columns here, so the count of words is the width. Let them run `one-word`.

## Prerequisites

- Splitting a string on a space, and reading a letter by its index.
- A loop inside a loop.
