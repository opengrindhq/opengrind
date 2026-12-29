## Pattern

A greedy scan: settle the pairs of neighbors from left to right, and never go back.

## Key insight

One change can always fix the pair on its left and the pair on its right, because two neighbors forbid at most six of the 26 letters. So on a clash, change the right letter and skip the next pair.

## Questions that lead there

1. Show `question`. Which pairs of neighbors in this word clash? Does z clash with a?
2. How could you be sure of the fewest changes with no cleverness at all? What would you need to remember about the letter before?
3. Show `letter-table`, then step through it. Why are the red cells left out when the word's own letter is kept?
4. How many checks is that for each position? Did it often matter which new letter was used?
5. Show `one-change` with only its first stage. If y is replaced, which letters does x forbid? Which does z forbid?
6. Show the rest of `one-change`. What is the largest number of letters two neighbors can forbid? What does that leave?
7. So how many pairs can one change fix?
8. Two letters clash, and everything before them is settled. Which of the two would you change, and why?
9. After that change, which pair is the next one worth checking? Show `scan`, then step through it.
10. Look at the two red pairs at the end. Do they share a letter? What does that say about any other plan?
11. What goes wrong if every clash adds one? Show `every-clash`, then step through it.

## Traps

- **Counting every clashing pair.** Ask: "If you change the middle letter, how many pairs does that fix?" Let them run `three-same-trap`.
- **Checking only for equal letters.** Ask whether "a" may stand beside "b". Let them run `alphabet-run`.
- **Letting the alphabet wrap around.** Ask how far apart "a" and "z" are. Let them run `large-az-pattern`.
- **Stopping before the last pair.** Ask which two positions the final check compares. Let them run `two-letters`.

## Prerequisites

- Walking a string once by position.
- Turning a letter into its place in the alphabet, to measure how far apart two letters are.
