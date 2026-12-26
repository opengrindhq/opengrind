## Pattern

Dynamic programming over the last letter: scan once, and for each letter keep the longest valid run that ends there.

## Key insight

A last letter and a length allow only one valid piece. Cutting letters off the front of a valid piece leaves a valid piece. So the longest run that ends at a letter covers every piece ending there, and the answer is the sum of 26 lengths.

## Questions that lead there

1. Show `question`. Which pieces of the string are in the endless alphabet, and which are not?
2. From one start, how do you find every valid piece? When can you stop?
3. How many valid pieces end in b and have length 3? What does that say about spotting repeats?
4. Show `every-start`, then step through it. Why does the second z add nothing?
5. How many steps is that when the string is the alphabet over and over, 100,000 letters long?
6. Look at the rows of the finished grid. Why does no row have a gap?
7. Two runs end in the same letter. Which one do you need to keep?
8. Show `one-pass`, then step through it. What happens to the row of z at the second z, and why?
9. How does the run carry on from z to a?
10. How do you get the answer from the row called best?

## Traps

- **Counting every occurrence.** Ask: "Does abc appear once or twice in abcabc, and does the answer count it twice?" Let them run `repeats-trap`.
- **Overwriting with the latest run.** Ask: "After a later, shorter run ends in c, which pieces ending in c are still in the string?" Let them run `overwrite-trap`.
- **Breaking the run at z.** Ask: "Which letter comes after z here, and what does your comparison say?" Let them run `wrap-run`.

## Prerequisites

- Reading a string once while keeping a running count.
- Remainders, so that z followed by a counts as one step.
