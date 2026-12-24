## Pattern

A group of recent values that changes a little on each call, so you update its total instead of adding it up again. This is a fixed-size sliding window.

## Key insight

On each call one value joins the group and at most one leaves. So the total changes by at most those two values, and the average is the total divided by how many values are held.

## Questions that lead there

1. Show `question`. Which values does the last call average?
2. What does the very first call return, when only one value is here?
3. How would you answer each call in the simplest way? Show `add-again`, then step through it.
4. Compare the last two rows of the grid. Which values did both calls add up?
5. With a size of 10,000, how much of each call's work was already done by the call before?
6. So what changes in the total from one call to the next?
7. Which value leaves, and on which calls does none leave? What could hold the values so that one is easy to find?
8. Show `one-in-one-out`, then step through it. What do the grey cells cost?
9. What do you divide by, and why isn't it always the size?

## Traps

- **Averaging every value seen.** Ask: "Should a value from long ago still count?" Let them run `window-trap`.
- **Dividing by the size too early.** Ask how many values have arrived on the first call. Let them run `window-larger-than-stream`.
- **Removing a value one call too early.** With `>=` in place of `>`, a queue that has just filled loses a value it still needs. Ask what is left to divide by when the size is 1. Let them run `single-window`.

## Prerequisites

- Queues: values join at the back and leave from the front.
- Keeping a total up to date as values are added and taken away.
