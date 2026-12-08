## Pattern

Counting substrings that meet a condition on how many different letters they hold, done with a window whose ends only move forward.

## Key insight

Counting windows with at most k different letters is easy in one pass. Those windows include all the ones with exactly k, plus the ones with fewer letters. Counting the windows with at most k minus 1 letters and subtracting leaves exactly the ones with k letters.

## Questions that lead there

1. How many substrings does a string of length n have, and how many of them start at a given position?
2. If you fix the start, what happens to the number of different letters as the end moves right?
3. Can you count every window with at most some number of letters in one pass? What would the left end have to do?
4. Which windows does the count with at most k include that you do not want?
5. If you count the same thing with one fewer letter allowed, what is left over?

## Traps

- **One substring per right end.** Counting a single substring for each end misses the extra starts. Ask how many substrings end at the last letter of the word. Let them run `triple-run`.
- **Counting windows with fewer letters.** Ask whether a window with one letter should be in the answer when k is two. Let them run `zzyyxzz-pairs`.

## Prerequisites

- Sliding windows with a count of letters in each window.
- Counting substrings: a run of n equal characters has `n * (n + 1) / 2` substrings.
