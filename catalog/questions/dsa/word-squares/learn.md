## Pattern

Backtracking with a prefix index: fill the square a row at a time, and look up the words that can go in each row.

## Key insight

Row `k` must read the same as column `k`, and the rows above have already put `k` letters in that column. So the start of the row is fixed before we choose a word. File every word under each way it can start, and one entry holds exactly the words that fit.

## Questions that lead there

1. Show `question`. Which column does the last row match? How would you check that a finished grid is a square?
2. Put `dad` in the first row. Which other cells of the grid do you now know?
3. So which words can go in the second row? How many letters of the third row are fixed when you reach it?
4. How would you find every square this way? Show `check-every-word`, then step through it.
5. When a row has no word that fits, what do you do? And after a square is saved?
6. Why must a word match every fixed letter? Show `one-letter-check`, then step through it.
7. In `check-every-word`, 7 rows each looked at 4 words. What if there were 1000 words?
8. Every row asks the same kind of question about the list. What is it, and could you answer it before the search starts?
9. Under which starts would you file `dad`? Show `file-words`, then step through it.
10. What does a row do now? Show `read-one-entry`, then step through it. What does it mean when there is no entry?

## Traps

- **Checking only the first letter.** Ask how many letters the third row's column holds once two rows are placed. Let them run `first-letter-only`.
- **Using each word once.** Ask whether a row may copy a word already used above it. Let them run `reuse-same-word`.
- **Not taking a word back.** Ask what the rows hold when the search returns from a full square. Let them run `example-4`.

## Prerequisites

- Recursion: trying a choice, going deeper, and undoing the choice.
- The start of a string, and a map from a key to a list of values.
