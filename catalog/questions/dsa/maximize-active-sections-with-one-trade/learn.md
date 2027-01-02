## Pattern

Split the string into runs, then scan them once, adding the two lengths beside each run of 1s.

## Key insight

The run of 1s you turn off comes back when the joined 0s are filled, so it costs nothing. The gain is the 0s on its left plus the 0s on its right.

## Questions that lead there

1. Show `question`. Which runs of 1s here have a 0 on both sides?
2. How would you find the best trade with no cleverness at all? Show `every-trade` at its start.
3. Step once. What happened to the blue cells, from the top row to the bottom one?
4. So which cells are really new, and how many are there on each side?
5. Step again. Here the longest run of 0s was somewhere else. What was lost?
6. Which run of 1s would have been the better one to turn off, to win those same green cells?
7. How much work is it to copy and reread the whole string for each run of 1s, when `s` has 100,000 characters?
8. What is the least you need to know about the string to work out every gain? Show `pair-scan`, then step through it.
9. Why are the two grey boxes never the one we turn off?
10. What should you return when no run of 1s has a 0 on both sides?

## Traps

- **Trading a run of 1s at an end.** Ask what stands on its other side, remembering the imagined 1. Let them run `example-2`.
- **Taking the longest single run of 0s.** Ask what the trade must do before it fills anything. Let them run `wide-gap`.
- **Subtracting the 1s that were turned off.** Ask whether those cells are on or off when the trade ends. Let them run `example-3`.
- **Returning only the gain, or 0 when no trade helps.** The trade is optional, and the 1s already there count. Let them run `all-ones`.

## Prerequisites

- Walking a string and grouping equal characters that stand together.
- Keeping the largest value seen so far.
