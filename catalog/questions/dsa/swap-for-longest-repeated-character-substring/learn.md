## Pattern

Sliding window, once for each letter: keep the longest stretch with at most one gap, and limit what it counts by the letter's copies.

## Key insight

One swap fills one gap, so look for the longest stretch of one letter with at most one other letter in it. The letter that fills the gap must already be in the text. So a stretch counts its size, but never more than the number of copies.

## Questions that lead there

1. Show `question`. Which swap would you make here, and how long is the run it gives?
2. How would you be sure, with no cleverness at all? Show `every-swap`, then step through it.
3. How much work is that for 20,000 letters?
4. Look at the green swaps. What do they have in common?
5. So instead of a swap, what kind of stretch should we look for?
6. Show `spare` up to the stretch. It has five boxes and one gap. Where can the missing letter come from?
7. Show the swap. How long can a run of one letter ever be?
8. Now fix one letter and move along the text. What do you do when a second gap comes in? Show `window`, then step through it.
9. Could the left end ever need to go back?
10. When the window is longer than the number of copies, what does it count?
11. Why do we need a pass for every letter, and what does that cost?

## Traps

- **Counting copies that don't exist.** Ask: "Where does the letter that fills the gap come from?" Let them run `no-spare-letter`.
- **Measuring before the left end moves.** Ask: "How many gaps are in the window at the moment you measure it?" Let them run `one-gap`.
- **Adding one to a single run.** The filled gap can join two runs. Ask: "What is on the other side of the gap?" Let them run `mid-run`.
- **Counting only the letters already in place.** Ask: "Who fills the gap, and does that box count?" Let them run `alternating`.
- **Trying every swap.** It is right but too slow. Ask: "How many pairs of positions are there?" Let them run `one-odd-letter`.

## Prerequisites

- Counting how often each letter occurs in a string.
- Walking a string with two indices.
