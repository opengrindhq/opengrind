## Pattern

Interval DP: answer the question for every stretch of the string, by choosing the partner of its first bracket.

## Key insight

Once the partner of the first bracket is fixed, the part inside the pair and the part after it are separate, because pairs never cross. Each must balance on its own. We never need to choose what an X becomes, only who its partner is.

## Questions that lead there

1. Show `question`. With no X in the string, how would you check it?
2. An X can be any of six brackets. How would you find the answer with no cleverness? Show `every-fill`, then step through it.
3. How many fills does a string of 20 X's have?
4. Look at the first character of any valid string. What must it do, and what must exist later? Show `one-partner`, only the string.
5. Suppose its partner is at position 3. Can a pair start between them and end after them? Show the guess, then the two parts.
6. So what must be true of each part? Which question is that?
7. Which two characters can be partners when one of them is an X? When both are?
8. Does a part of odd length ever balance? Which positions can you skip?
9. Different guesses ask about the same part. What would you keep? Show `remembered`, then step through it.
10. Why not only count how many brackets are open? Show `kinds-ignored`.

## Traps

- **Counting without the kinds.** Ask which bracket the closing one meets. Let them run `type-mismatch-trap`.
- **An X that only opens.** Ask what else an X can be. Let them run `wild-pair`.
- **Checking only the part inside the pair.** Ask what happens to the characters after the partner. Let them run `wild-nested`.
- **Always taking the nearest partner that fits.** Ask what to do when that guess fails. Let them run `example-1`.
- **Trying every fill.** Ask how the work grows with each X. Let them run `max-all-wild`.

## Prerequisites

- Checking a string of brackets with a stack.
- Recursion, and remembering answers that come up again.
