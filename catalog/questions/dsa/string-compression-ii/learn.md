## Pattern

Dynamic programming over a position and a budget. Decide what happens to the first letter, and the rest is the same question on a shorter string.

## Key insight

The first letter either goes or starts a run, and we choose where that run ends. What is left depends only on where it starts and how many deletions remain, so each such pair is solved once.

## Questions that lead there

1. Show `question`. How long is the encoded text before any deletion? Which single deletion makes it shorter?
2. How would you find the best deletions with no cleverness at all? Show `every-set`, then step through it. What came up more than once?
3. How many sets of deletions can 100 letters have?
4. Look only at the first letter. What can happen to it?
5. Say it stays and starts a run. How can that run get past a different letter, and what does that cost?
6. Show `first-letter`, one choice at a time. Before each one, ask for the run's cost and the rest.
7. What do you need to know about the blue part to solve it? Does it matter how you got there?
8. So how many different questions are there for `n` letters and `k` deletions?
9. Which of them has to be solved first? Show `fill`, then step through it. Before each step, ask which cell holds the rest.
10. In `fill`, when is it better to drop the first letter than to keep it?
11. How much work is one cell, and how much is the whole grid?

## Traps

- **Deleting whichever letter helps most right now.** Ask: "Could two deletions that each look weak be the best pair?" Let them run `greedy-trap`.
- **Always keeping the letter a run would start with.** Ask what is left if that letter goes. Let them run `lead-trap`.
- **Counting every run as two characters.** Ask how many characters a run of twelve takes. Let them run `twelve-same`.
- **Writing a count of 1.** Ask how a run of one letter is written. Let them run `single-letter-kept`.

## Prerequisites

- Run-length encoding: a run is its letter and its count, and a single letter has no count.
- Recursion on the rest of a string.
- Filling a grid so that every cell read is already final.
