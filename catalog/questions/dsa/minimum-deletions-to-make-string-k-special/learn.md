## Pattern

Count the letters, then try each count as the lowest one kept and price it.

## Key insight

Once the lowest kept count is fixed, every letter has one cheapest choice: delete it, trim it or leave it. The lowest count can always be raised to one that a letter already has, at no extra cost. So there are at most 26 values to try.

## Questions that lead there

1. Show `question`. Which two letters are too far apart, and what is one deletion that fixes it?
2. Does it matter where a letter stands in the word? What do we need to know about each letter?
3. A gap is too wide. What are the two ways to close it?
4. Say I tell you the lowest count we keep. What is the most copies any letter may have?
5. What happens to a letter with fewer copies than the lowest count? Can it be saved?
6. Show the first stage of `raise-lowest`. No letter has that lowest count. What does it cost?
7. Now raise it to the next row length. Which rows are deleted, and what happens to the trimming? Show the last stage.
8. So which values are worth trying, and how many can there be?
9. Show `try-each`, then step through it. How does each step's cost split into deleted rows and trimmed squares?
10. Why does the longest row on its own cost so much?
11. Show `keep-all`. What is this code paying six deletions for?

## Traps

- **Keeping every letter.** Ask what it costs to delete the single b instead. Show the picture keep-all, then let them run `rare-letter-trap`.
- **Trimming down to the lowest count.** A letter may keep up to k more copies than that. Let them run `example-3`, where nothing needs deleting.
- **Only deleting rare letters.** Keeping the most common letter whole can force out every other letter. Let them run `example-4`, where trimming one c saves the a's and the e's.

## Prerequisites

- Counting how often each letter appears.
- A loop inside a loop over a short list.
- Saying why a value never needs trying.
