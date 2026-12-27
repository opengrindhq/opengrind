## Pattern

One pass over neighbouring pairs, adding one answer for each pair.

## Key insight

Only the first letter and the last letter of each word matter. The letters between them never change an answer, so a pair costs at most two comparisons, however long its words are.

## Questions that lead there

1. Show `question`. Which pairs does the list have? How many are there for four words?
2. Take `apple` and `ale`. Which letters did you look at to decide?
3. Could any other letter of those words change your answer?
4. What do you do at each position, and what do you add to the result? Show `walk`, then step through it.
5. Before the second step, ask: the first letters of `ale` and `egg` differ. Do you still need the last letters?
6. What is the last position that has a word after it?
7. What if we compared only the first letters? Show `first-only`, then step through it.
8. What are the first letter and the last letter of `x`? Do you need an extra rule for a one-letter word?
9. How much work is one pair, and how many pairs are there?

## Traps

- **Comparing only the first letters.** Ask: "Do egg and ever match?" Show the wrong turn that compares only the first letters, then let them run `shared-first-letter`.
- **Comparing only the last letters.** Ask: "Do lever and rover match?" Let them run `level-run`.
- **Going on to the last word.** Ask: "Which word comes after the last one?" Let them run `two-matching`, which has only one pair.
- **Ignoring case.** Ask: "Is capital A the same letter as small a here?" Let them run `case-matters`.
- **Treating a one-letter word as a mismatch.** Ask: "What is the last letter of q?" Let them run `single-letters`.

## Prerequisites

- Reading a letter of a string by its position, including the last one.
- A loop over the positions of a list.
