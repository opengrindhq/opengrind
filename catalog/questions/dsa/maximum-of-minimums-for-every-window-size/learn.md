## Pattern

Monotonic stack: find how far each value stretches as the smallest one. Then record one answer per value, and carry the answers from longer sizes to shorter ones.

## Key insight

Don't ask each window for its smallest value. Ask each value for the widest window where it is still the smallest, so there are only N windows to measure. Drop an end value from any window, and its smallest value never goes down. So each size does at least as well as the next longer one, and that fills the gaps.

## Questions that lead there

1. Show `question`. What are the windows of size 2, and what is the smallest value in each?
2. How would you find every answer with no cleverness at all? Show `every-window`, then step through it.
3. About how many windows do 10,000 values have?
4. Look down the finished grid. How many different values fill it? What does that suggest?
5. Pick one value. How far can a window stretch while that value is still its smallest?
6. If we measure only that window for each value, which sizes get an answer? Show `widest-window`, then step through it.
7. Two equal values share a window. Which of them should take the widest one?
8. Take a window and drop an end value. What can happen to its smallest value?
9. So how do you fill a size that got nothing, or too little? Show `carry-down`, then step through it.
10. Now find where each value stops. A small value arrives. What does it tell the larger ones before it? Show `find-edges`, then step through it.
11. Why can a value that was ended be forgotten?

## Traps

- **Starting the best values at zero.** Ask: "What if every value is negative?" Let them run `negative-run`.
- **Skipping the carry.** Ask: "Does every size get a value of its own?" Let them run `dip-trap`.
- **Looking only to the left.** Ask: "Can the window also stretch past the value to its right?" Let them run `dip-trap`.
- **Stopping at an equal value on both sides.** Ask: "Which of the equal values reaches across the others?" Let them run `repeat-dips`.

## Prerequisites

- Arrays and a single left-to-right pass.
- Windows, and what the smallest value of a window means.
- Stacks, with push and pop.
