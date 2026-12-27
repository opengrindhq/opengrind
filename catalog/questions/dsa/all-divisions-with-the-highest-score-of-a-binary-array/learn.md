## Pattern

One pass with a running total: each split's score comes from the one before it, not from a fresh count.

## Key insight

Moving the split one place moves one element from the right part to the left. A 0 adds 1 to the score, and a 1 takes 1 away.

## Questions that lead there

1. Show `question`. At split 2, which elements score a point?
2. How many splits does an array of five elements have? Why not five?
3. How would you find the best score with no cleverness? Show `every-split`, then step through it.
4. Each count reads the whole array. How many looks is that for 100,000 elements?
5. Put two neighbouring rows side by side. Which elements changed sides? Show `one-place-right`, its first part.
6. The split passed a 1. What happens to the score? And if it passes a 0? Show the second part.
7. At split 0 every element is on the right. What is the score there?
8. So what do you need to know to get the next score? Show `one-pass`, then step through it.
9. A new score ties the best. What do you do with that split? And if it beats the best? Show `better-score`, then step through it.
10. Which split does a loop over the elements never reach? Show `one-short`, then step through it.

## Traps

- **Dropping ties.** Ask: "What happens when a later split matches the best score you already have?" Let them run `ties-spread`.
- **Leaving out the last split.** Ask: "Which split has every 0 on its left?" Let them run `zeros-at-end`.
- **Keeping old splits after a higher score.** Ask what the list should hold once a split beats the ones in it. Let them run `example-2`.
- **Counting the 1s on the left.** Ask which part a 1 has to be in to score. Let them run `all-ones`.

## Prerequisites

- Reading an array once from left to right, with a count carried along.
- Keeping the highest value seen so far.
