## Pattern

Binary search for where the answer starts. The `k` nearest values are always one block of neighbours, so we search over the block's start instead of picking values.

## Key insight

Compare a block's first value with the value just after the block. If the first is farther from `x`, trading it for the one after is better, so the answer starts later. If not, it starts here or earlier. Either way, half the possible starts can go.

## Questions that lead there

1. Show `question`. Which two values are nearest to 6?
2. How would you find them with no cleverness at all? Show `by-distance`, then step through it.
3. Look at the kept values in the list. Why do they sit side by side?
4. Where in the list can the farthest value be? Show `drop-ends`, then step through it.
5. When the two ends are equally far, which one goes, and why?
6. That drops one value at a time. If the answer is one block, what is the only thing we need to find?
7. How many places can a block of `k` start? Show `halve` at its start.
8. Slide a block one place right. Which value leaves, and which comes in? When is that a good trade?
9. If the trade is good, what can you say about every block before this one? Step through `halve`.
10. What if the first value and the one after are the same number, below `x`? Try `[-4, -4, -4, 4]` with `k = 1` and `x = 3`.

## Traps

- **Moving right on a tie.** The smaller value counts as nearer, so it must stay. Let them run `tie-equal-distance`.
- **Moving the high end to one before the middle.** The block at the middle may be the answer. Let them run `consecutive-run`.
- **Looking to one side of x.** Ask where the nearest values sit around the place x would go. Let them run `one-sided-miss`.
- **Letting a block start too late.** The last possible start is n minus k. Ask where the value after the block would be for a later start. Let them run `x-above-all`.
- **Comparing distances when values repeat.** Equal values are equally far, which looks like a tie and sends the search left. If x is above them, the answer is to the right. Our third solution compares distances, so it gets the list in question 10 wrong. Comparing x minus the first value with the value after the block minus x gets it right.

## Prerequisites

- Binary search on a sorted list, keeping the two ends right as the range shrinks.
- Distance on a number line, as an absolute value.
