## Pattern

Dynamic programming over two strings: a table with a cell for every pair of letters, one from each string. Fix the one position that differs, then count how far the letters match on each side of it.

## Key insight

Every pair that counts has exactly one difference. Fix that difference, and the pair can start at it or at any matching letter just before it, and end at it or at any matching letter just after it. The two choices are free of each other, so they multiply. Two tables give both counts for every pair of letters.

## Questions that lead there

1. Show `question`. Which single letters differ? Do the two whole strings count as a pair?
2. How would you count the pairs with no cleverness at all? Show `every-start`, then step through it.
3. Look at the red letters in the first step. Why can the walk stop there?
4. At the last step, what did an earlier walk already compare? How bad does that get for two strings of 100 letters?
5. A pair that counts has one difference. What if you pick that position first? Show `one-difference` up to the difference. What must be true of every other position?
6. How far left can the pair reach? How many places to start is that? Ask the same for the right, then show the next two stages.
7. If there are 2 places to start and 3 places to end, how many pairs is that? Show the last stage, and check them in the grid.
8. We need the two counts for every pair of letters. If you know the count for the two letters just before, what is the count here? Show `letters-before`, then step through it. Before each step, ask what the purple cell will be.
9. Which order fills the table for the letters after? Which of its cells do you read for a difference at i and j?
10. Show `each-difference`, then step through it. At o and e, ask for the product first. Why is no pair counted twice?

## Traps

- **Counting around equal letters.** Ask what the count is for q and q, and whether that pair has a difference. Let them run `single-letters-same`.
- **Walking on past a second difference.** Ask how many positions a longer pair from the same starts would differ in. Let them run `reversed`.
- **Leaving out the plus one.** Ask whether a pair can be the two differing letters alone. Let them run `ab-and-ac`.
- **Adding the two choices.** Ask them to list the pairs around o and e in noon and neon. Let them run `noon-and-neon`.
- **Reading the wrong cell after a difference.** The count that begins at two letters that differ is always 0. Let them run `cat-and-cut`.
- **Lining the strings up.** Ask whether both pieces must start at the same position. Let them run `mo-twice`.

## Prerequisites

- Strings and their letters, and reading them by position.
- Nested loops, and a table filled row by row.
- Multiplying two free choices to count combinations.
