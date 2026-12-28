## Pattern

A sliding window over the ones: each group of `k` neighbouring ones gives one candidate.

## Key insight

A zero at either end of a substring adds length but no ones. So a shortest one starts and ends on a `1`, and only the groups of `k` neighbouring ones are left to check.

## Questions that lead there

1. Show `question`. Can you find a piece of the string with exactly 3 ones? Is there a shorter one?
2. How would you find the answer with no cleverness? Show `every-substring`, then step through it.
3. How many substrings is that for 100 digits?
4. The green cells form blocks. What do all the substrings in one block have in common?
5. Which cell of a block is the shortest?
6. Show `trim` up to the first stage. This substring counts. What could you cut off it without changing the count?
7. Show the rest of `trim`. What must the first and last digit of a shortest one be?
8. If you know the first one of a group of 3, do you have any choice about the last?
9. How many groups of 3 neighbouring ones do 6 ones make? Show `groups-of-ones`, then step through it.
10. At the last step two candidates are 4 long. How do you choose?

## Traps

- **Keeping the first shortest one found.** Ask: "Two candidates have the same length. Which one does the question want?" Let them run `first-shortest-trap`.
- **Comparing the strings before their lengths.** Ask: "Can a longer string come first in the order?" Let them run `example-2`.
- **One group too few.** Ask: "How many groups are there when k is the number of ones?" Let them run `four-ones`.
- **Leaving zeros at the front.** A window that grows to k ones can still start on a zero. Ask what cutting it off would change. Let them run `gap-of-one`.
- **Returning something when nothing counts.** Starting the best as the whole string gives a wrong answer when there are too few ones. Let them run `example-3`.

## Prerequisites

- Substrings, and cutting one out by its two ends.
- Lexicographic order: comparing two strings at the first place they differ.
