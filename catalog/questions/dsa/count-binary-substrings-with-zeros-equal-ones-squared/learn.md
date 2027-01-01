## Pattern

Fix one count so the length is settled, then check every window of that length with prefix sums.

## Key insight

A substring with `k` ones needs `k × k` zeros, so it must be `k + k × k` long. Only about √n of those lengths fit in the string.

## Questions that lead there

1. Show `question`. The whole string has 2 ones. How many zeros does it need, and does it have them?
2. How would you count the substrings that fit with no cleverness at all? Show `every-substring`, then step through it.
3. How many substrings does a string of 20,000 characters have?
4. Say a substring has exactly 2 ones. How long must it be? Show `settled-length`, one row at a time.
5. Could a substring of length 3, 4 or 5 ever fit?
6. What is the largest number of ones worth trying for 20,000 characters?
7. For one length, what is left to check in each window? Do you need to count the zeros?
8. How can you know the ones in any window without reading it again? Show `running-ones`, then step through it.
9. Which two boxes of `prefix` give the ones in a window? Show `windows`, then step through it.
10. How many cells of the grid did we check, and why could we leave the rest?

## Traps

- **Skipping the last window.** Ask: "Where does the last window of this length start?" Let them run `last-window-only`.
- **Stopping one length early.** Using `<` where `<=` is needed drops the window that is the whole string. Let them run `example-2`.
- **Starting from zero ones.** The length is then 0, and empty substrings get counted. Let them run `single-one`.
- **Squaring the wrong count.** Ask which count gets multiplied by itself. Let them run `example-2`.

## Prerequisites

- Loops over every start and end of a substring.
- Running totals over a list, and subtracting two of them.
