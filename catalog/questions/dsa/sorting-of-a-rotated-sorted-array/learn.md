## Pattern

One pass that compares neighbours to find where a shifted sorted list begins, then a read that goes round the end.

## Key insight

The shift leaves two climbing runs side by side. A value can fall only where they meet, and that is where the sorted list begins.

## Questions that lead there

1. Show `question`. Which values moved, and did their order among themselves change?
2. How would you get the sorted list back with no cleverness at all? Show `every-start`, then step through it.
3. How much work is that for 10,000 values?
4. Look at the red pair in each row. Is it a new fall each time, or the same one?
5. So what did the first row already tell us?
6. Think of the list as two climbing runs. Where can a value be smaller than the one before it? Show `find-drop`, then step through it.
7. Why can the scan stop at the first fall?
8. You know the start. How do you write out the rest, past the end of the list? Show `read-round`, then step through it.
9. What does the code do when nothing falls?
10. Two neighbours are equal. Is that a fall, and why not?

## Traps

- **Stopping the scan one short.** Ask: "Which pair is the last one you compare?" Let them run `pivot-at-end`.
- **Starting from the first smallest value.** Ask what happens when the smallest value is there twice. Let them run `min-first-not-drop`.
- **Counting equal neighbours as a fall.** Ask whether a sorted list may repeat a value. Let them run `example-3`.
- **Forgetting the values before the start.** The answer must have as many values as the input. Let them run `example-1`.

## Prerequisites

- Comparing neighbours in one pass over an array.
- The remainder operator, to go from the last position back to 0.
