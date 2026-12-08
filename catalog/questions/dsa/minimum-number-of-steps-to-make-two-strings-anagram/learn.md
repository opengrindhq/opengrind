## Pattern

Compare two collections by how many of each kind they hold, not by where each item sits.

## Key insight

Two strings are anagrams exactly when every letter appears the same number of times in each. So the question is how far apart those counts are, and each step can close one gap.

## Questions that lead there

1. Does the order of the letters matter for the answer?
2. For each letter, how many more times does s have it than t?
3. Which of those differences cost a step, and which are free?
4. Could a letter of t that is too common be changed into one that is missing? How many such changes are needed?
5. How many different letters are there, and what does that say about the size of the table you need?

## Traps

- **Checking only whether a letter exists.** Ask what happens when a letter is in both strings but appears a different number of times. Let them run `counts-matter`.
- **Comparing position by position.** Ask whether a shuffled string has the same letters. Let them run `reorder`.

## Prerequisites

- Counting items into a table, one slot for each kind.
- Thinking of a change as one item swapped for another.
