## Pattern

A grid that must equal itself flipped over its diagonal, checked by swapping row and column numbers.

## Key insight

Letter `j` of row `i` and letter `j` of column `i` sit at row `i`, column `j` and at row `j`, column `i`. So each letter needs an equal partner across the diagonal, and a missing partner is a mismatch.

## Questions that lead there

1. Show `question`. How do you read column 1, and which row must it equal?
2. How would you check this just by following the rule? Show `columns`, then step through it.
3. In that picture, what does a column do at a blank cell?
4. The loop stops at the last word. Could a longer word slip past it? How long must row 0 be?
5. Building a string for each column takes extra space. Where is each of its letters already stored?
6. Take the letter at row 0, column 2. Which cell holds letter 2 of column 0?
7. So which cell must match row `i`, column `j`? Show `walk`, then step through it.
8. What are the two ways that a partner can fail? Show `differs`, then `missing`, and step through each.
9. Each pair is met twice. Is it safe to walk only one side of the diagonal?

## Traps

- **Reading a partner in a word that is too short.** Ask: "Which cell does the first letter of row 2 look at?" Let them run `example-2`.
- **Reading a partner in a word that isn't there.** Ask what the second letter of a single word is matched with. Let them run `long-single-row`.
- **Stopping each row at the number of words.** The rest of a long row is never looked at. Let them run `long-single-row`.
- **Walking only one side of the diagonal.** Ask which letters the loop never visits. Let them run `extra-row-letter`.

## Prerequisites

- Strings, and reading one letter by its position.
- A loop inside a loop over the rows and columns of a grid.
