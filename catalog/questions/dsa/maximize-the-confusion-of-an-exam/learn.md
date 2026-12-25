## Pattern

A sliding window with a count of each letter. It grows on the right, and gives up letters on the left only while both counts are above `k`.

## Key insight

To make a stretch all one letter, change the letter there is less of. So a stretch fits when the smaller of its two counts is at most `k`. When both counts pass `k`, a longer stretch from the same start can't fit either. So that start is finished, and the left end never moves back.

## Questions that lead there

1. Show `question`. Take the first four answers, `TTFT`. How many changes make them all `T`? How many make them all `F`?
2. For any stretch, which letter would you change? So what does a stretch cost?
3. How would you find the longest one with no cleverness at all? Show `every-start`, then step through it. Why does the walk from 0 stop, and why is the rest of its row crossed out with no count?
4. How much work is that for 50,000 answers that are all the same? In `every-start`, which letters do the walks from 4 to 7 count again?
5. When the walk from 0 fails at the fifth letter, must we throw the whole stretch away? Which end should give up letters, and until when?
6. Show `window` and step through it. Before each step, ask whether the new letter still fits, and which letter would be changed.
7. At the step where `left` moves for the first time, why is the rest of rows 0 and 1 crossed out, even past `right`?
8. The letter to change went from `F` to `T` partway. What in the code noticed that?
9. How far can `left` and `right` each travel? What does that make the total work?

## Traps

- **Only turning F into T.** Ask: "Could the best run be made of F's? Which answer would you change to get it?" Let them run `f-run-trap`.
- **Starting again at the letter that broke the window.** Ask: "Which starts did you just throw away?" Let them run `restart-trap`.
- **Measuring the window before it fits.** Ask what the length means while both counts are still above k. Let them run `example-4`.

## Prerequisites

- Counting letters, and updating a count when a letter enters or leaves.
- Moving two indices along a string.
