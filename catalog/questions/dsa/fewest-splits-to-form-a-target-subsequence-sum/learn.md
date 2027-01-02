## Pattern

Count the copies of each power of two, then supply the target's bits from the smallest up, taking the cheapest local choice at each one (a greedy walk).

## Key insight

Spare small copies join into the next size free, while going down costs one split per level. So settle sizes from the smallest up, and when one is missing, halve the nearest bigger number.

## Questions that lead there

1. Show `question`. What happens to the total of the list when you halve a number? When is the answer -1?
2. How would you check whether a list of powers of two can make the target, with no splits at all?
3. How would you find the fewest splits with no cleverness? Show `split-by-split`, then step through it. Why does the first list that works have the fewest?
4. One number, 2^30, and a target of 1: how many splits is that? How many lists would the search build?
5. Back to the example. Write 47 in binary. What do the 1s tell you about the numbers we need?
6. We have three 1s and need one. What can the other two do for us, and does it cost anything?
7. We need a 4, and have only a 16 and a 32. Which do you halve? How many splits, and what is left over each way?
8. Could the 32 ever be the better one to halve? Take the 16 first, then halve the 32 once, and compare the two lists.
9. Why start from the smallest size and not the biggest? Show `smallest-up`, then step through it.

## Traps

- **Not joining spare copies.** Ask: "What do two spare 1s add up to?" Let them run `small-pairs-trap`.
- **Counting a long split as one operation.** Halving a 4 down to a 1 takes two splits. Let them run `chain-of-splits`.
- **Forgetting the spares left on the way down.** Halving a 4 down to 1s also leaves a 2. `chain-of-splits` catches this too.
- **Halving the biggest number.** Ask how many splits each choice takes. Let them run `two-splits-make-nine`.
- **Forgetting the answer -1.** Ask what the total says before any splitting. Let them run `one-too-small`, where the walk finds nothing bigger to halve.

## Prerequisites

- Reading a number in binary, and testing one bit of it.
- Counting values into a list.
- Saying why a cheapest-first choice is safe, at least informally.
