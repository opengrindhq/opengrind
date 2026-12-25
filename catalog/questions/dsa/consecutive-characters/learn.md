## Pattern

A single pass that keeps two numbers: the length of the stretch ending at this letter, and the longest stretch so far.

## Key insight

The stretch ending at a letter depends only on the letter before it. If they match, it is one longer than the stretch ending there. If they differ, it is this letter alone, with length 1. So no letter needs a second walk.

## Questions that lead there

1. Show `question`. Where does each stretch end, and why there?
2. How would you find the longest stretch with no cleverness at all? Show `every-start`, then step through it.
3. Look down the columns of that grid. Which letters are read by more than one walk?
4. How many letters is that for 500 copies of one letter?
5. Can a walk that starts inside a stretch ever be the longest? Why not?
6. Say the stretch ending at the letter before has length 3. This letter matches. How long is the stretch ending here? What if this letter differs?
7. So what do you need to remember, and what can you forget? Show `one-pass`, then step through it.
8. When the letter differs, why does `run` go back to 1 and not to 0? Show `zero-restart`, then step through it.
9. What if we compared `run` with `best` only when the letter differs? Show `late-compare`, then step through it.

## Traps

- **Starting a new stretch at 0.** Ask: "How many letters does the new stretch have once you've read its first one?" Let them run `run-inside`.
- **Comparing only when the letter differs.** Ask: "Which letter ends the last stretch here?" Let them run `run-at-end`.
- **Starting the best at 0.** Ask for the answer when the string has one letter, so the loop never runs. Let them run `single-letter`.
- **Counting every copy of a letter.** Ask whether two groups of a's with a b between them are one stretch. Let them run `total-count-trap`.
- **Walking from every start.** Ask how many letters that reads when all 500 are the same. Let them think about `one-letter-max`.

## Prerequisites

- Looping over a string with an index.
- Keeping the largest value seen so far.
