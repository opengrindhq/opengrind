## Pattern

Take off the full copies with a division, then run a sliding window over two copies for the remainder.

## Key insight

Any `n` neighbours in the repeated array add to the same total, wherever they start. So a full copy can come off a long run without changing what kind of run is left.

## Questions that lead there

1. Show `question`. If a run starts in the third copy, is it new, or have we seen it already?
2. So how many starts are worth trying, and when does each walk stop? Show `every-start`, then step through it.
3. Why can we stop once the sum passes the target?
4. All values are 1 and the target is a billion. How long is one walk?
5. Show `sums-repeat` with only the sums. What do you see in the column for four values? Then show it.
6. Why do any four neighbours add to 10 here? Where does each 17 in the grid come from? Show the last stage.
7. So what do we divide the target by, and what is left to find?
8. How long can a run for the remainder be? How many copies does it need?
9. The window is above the remainder. Which end do we change, and how many values may have to go? Show `window`, then step through it.
10. In one column of the grid, why is everything above the window crossed out and everything below it grey?
11. The window's best is 2 values. What is the answer to the real question?
12. What if the remainder is zero? What if no window ever hits it?
13. Would searching two copies for the whole target have worked? Show `two-copies`, then step through it.

## Traps

- **Searching two copies for the whole target.** Show the picture of that mistake. Ask how many copies a run needs when the target is huge. Let them run `two-wraps-needed`.
- **Forgetting to add the full copies back.** The search finds the length for the remainder only. Let them run `example-4`: they get 2, not 6.
- **Searching one copy.** Ask whether a run can cross the end of the array. Let them run `wrap-around-window`: the 2 at the end joins the 3 at the front.
- **Dropping only one value.** One new value can push out several. Let them run `example-4`: the window skips past the pair 4, 3, and they get 7.
- **Returning -1 for a zero remainder.** Ask what is left to find after the full copies. Let them run `two-wraps-needed`.
- **A total in 32 bits.** In C++ or Java, ask how large the total can get. Let them run `random-values`: the total there is about 5 billion, so it wraps and the split is wrong.

## Prerequisites

- Arrays and running sums.
- Division with a remainder.
- Moving two ends of a run along an array.
