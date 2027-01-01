## Pattern

A fixed-size sliding window: look at three neighbours, move one place, and look again.

## Key insight

The ends add up to half of the middle exactly when two times their sum is the whole middle. Doubling keeps everything an integer, so odd middles fail without a special case.

## Questions that lead there

1. Show `question`. Which values does one run use, and which two of them are added?
2. Does one run tell you anything about the next? So how many checks does the list need?
3. At which position does the last run start?
4. How would you check one run, straight from the rule? Show `halve`, then step through it.
5. In the last run the middle is 3. What is half of it, and can two integers add up to that?
6. What does `3 / 2` give in the language you use?
7. The trouble comes from cutting the middle in half. What could you do to the ends instead? Show `double`, then step through it.
8. Why can a doubled sum never equal an odd middle, even a negative one?

## Traps

- **Halving with integer division.** Ask: "What is half of 3 in your code?" Let them run `odd-middle-trap`.
- **Rounding a negative half.** Division that drops the fraction turns half of -3 into -1. Let them run `negative-odd-middle-truncate`. Rounding down gives -2 instead, and `negative-odd-middle-floor` catches that.
- **Doubling the wrong side.** Ask which side was half of the other. Let them run `min-size-match`.
- **Stopping one run early.** Ask which three positions the last run uses. Let them run `example-2`.

## Prerequisites

- Arrays and a loop over positions.
- Integer division, and what it does to an odd number.
