## Pattern

Many range questions over a list that never changes. A segment tree keeps a short summary of each stretch, and a query joins the few summaries that cover its range. A separate count then checks the result.

## Key insight

Crossing out two different values together can never use up a value that fills more than half. So a stretch shrinks to one value and its extra copies, and two such summaries join in one step.

## Questions that lead there

1. Show `question`. How would you answer one window on its own?
2. Show `count-again`, then step through it. Which values are read more than once? What would 10,000 long windows cost?
3. The threshold is always more than half. How many values in one window can reach it?
4. Show `pair-off` with only the two halves. If you remove two different values together, how many copies of the winner can go with them?
5. Step to the end of `pair-off`. What does each half need to remember? How do the halves join?
6. In the right half, one value was left. Does it fill more than half of that half? So what is still missing?
7. A joined stretch can be joined again. What would you build with that? Show `build`, then step through it.
8. A window rarely matches one node. Which nodes can it take whole? Show `window`, then step through it.
9. How can you count one value inside a window without reading the window? Show `settle`, then step through it.
10. How many nodes can a query take on one level? So what does a query cost?

## Traps

- **Returning the candidate without counting it.** Ask whether a value that is left over must fill more than half. Let them run `no-majority-trap`.
- **Trusting a candidate because it has extra copies.** Ask how often the value 5 really appears in the second window. Let them run `example-4`.
- **Comparing the extra copies with the threshold.** Ask whether extra copies are all the copies. Let them run `example-1`.
- **Leaving out the right end in the count.** Ask what happens when the last position holds the value. Let them run `single-position`.
- **Counting the candidate in the whole list.** Ask which of its positions lie inside the window. Let them run `several-windows`.

## Prerequisites

- Finding one value that fills more than half of a list by pairing off different values.
- Binary search for the first position at or after a target.
- A binary tree stored in a list, with the children of node `k` at `2k` and `2k + 1`.
