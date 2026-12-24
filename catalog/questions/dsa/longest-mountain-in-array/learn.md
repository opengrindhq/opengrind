## Pattern

One pass along the array, counting the steps of the piece that ends at the current value.

## Key insight

A mountain's length is its steps up, plus the peak, plus its steps down. One walk can count both. A level step, or a climb after a fall, ends the piece, so the walk never goes back.

## Questions that lead there

1. Show `question`. Where is the longest mountain, and what makes it one?
2. How would you find it with no cleverness at all? Show `every-start`, then step through it.
3. Look at the last four rows of the grid. Which values does the code walk again and again?
4. You stand partway down a fall. What two numbers would tell you the mountain's length so far?
5. The next value is higher. Can the old mountain go on? Which value can the new one start from?
6. The next value is equal. What can you keep?
7. The next value is lower, but there was no climb. Is anything worth keeping?
8. Show `one-walk`, then step through it. Before each step, ask what the two counts will be.
9. When do you compare with the best length, and why is that often enough?

## Traps

- **Not starting again after a fall.** Ask: "You climb again. How many peaks does your piece have now?" Let them run `twin-peaks`.
- **Counting a level step as a climb.** Ask what an equal pair does to a strict rise. Let them run `plateau-trap`.
- **Measuring a slope with no peak.** Ask what must come after the top. Let them run `increasing-ramp`.
- **Leaving out the peak.** Two counts of steps are one short of the number of values. Let them run `value-limits`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running count and clearing it.
