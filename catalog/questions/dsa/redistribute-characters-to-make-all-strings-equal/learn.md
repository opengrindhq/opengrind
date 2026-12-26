## Pattern

Find what the moves can never change, count it once, and answer from the counts.

## Key insight

A move carries a letter to another word, so each letter's count over all the words stays fixed. Words that are the same hold equal shares of every letter. So the answer is true exactly when each count divided by the number of words leaves nothing over.

## Questions that lead there

1. Show `question`. Make one move by hand. What changed, and what stayed the same?
2. How many moves could you make next? Why is trying them all hopeless?
3. How many copies of each letter are there over all the words? Show `count-letters`, then step through it.
4. If the words end up the same, how many copies of h does each word hold? And of i? Show `short-share`, then step through it.
5. What sum tells you that a letter has copies left over?
6. If no letter has any left over, can moves always finish? Show `equal-shares`, then step through it.
7. How can a letter change its place in a word when each move needs two different words?
8. Is it enough to have at least one copy for each word? Show `enough-copies`, then step through it.

## Traps

- **Checking only the total length.** Ask which word gets the letter a when there is only one. Let them run `length-trap`.
- **Asking only for enough copies.** Ask where the third a goes when there are two words. Let them run `at-least-trap`.
- **Asking for exactly one copy per word.** Ask what happens with four copies of a letter and two words. Let them run `example-3`.
- **Checking whether the words already hold the same letters, each as many times.** Ask what a move could fix. Let them run `example-3`.

## Prerequisites

- Counting items with a map from a letter to a number, or an array of 26 numbers.
- The remainder of a division, and that a remainder of 0 means nothing is left over.
