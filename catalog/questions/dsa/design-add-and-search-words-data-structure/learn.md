## Pattern

A prefix tree of the stored words, searched depth first. A letter follows one branch; a dot tries every branch and backs up from dead ends.

## Key insight

Words that start the same share one path, so a query's letter rules out every other branch at once. Only a dot has to try more than one branch, and a mark where each word ends keeps a mere start from counting as a word.

## Questions that lead there

1. Show `question`. Which stored words could `.ad` match, and what does the dot stand for?
2. What is the simplest thing that works? Show `scan`, then step through it.
3. With 5,000 stored words of 25 letters, how many letter checks can one search make? And 5,000 searches?
4. mud and mad both get compared from the m. How could words that start the same share that work?
5. Show `build`, then step through it. dads passes through d, a, d. Why must the tree still say that dad was never added?
6. In the tree, what should a search do at a letter? At a dot?
7. What happens when a branch the dot chose leads nowhere? Show `walk`, then step through it.
8. Under m, the query wants an a. Which branch is never looked at, and why is that safe?
9. How much work can one search do when the query has two dots?

## Traps

- **No end mark.** Ask: "dads is stored. Is dad?" Let them run `prefix-only`.
- **A dot as a plain character.** Ask what a dot in the query should match. Let them run `dot-query-trap`.
- **Stopping after the first branch a dot tries.** Ask what happens when the dot's first letter leads to a dead end. Let them run `example-4`: the dot tries b and d before m, and both are dead ends.
- **A word added twice.** Ask what a second add of the same word changes. Nothing: the path and its mark are already there. Let them run `repeat-add`.

## Prerequisites

- Maps keyed by letters.
- Recursion over a tree: visiting a node's children and combining their answers.
