## Pattern

One pass from the right with a set of the values met so far, then a division that rounds up.

## Key insight

Steps only remove from the left, so what is left is always a tail of the array. Find the leftmost element that can stay before a value repeats. Everything in front of it must go, three elements at a time.

## Questions that lead there

1. Show `question`. After one step, which elements are left? Could a step remove only the two 2s?
2. How would you find the answer by doing just what the question says? When do you stop?
3. Show `check-again`, then step through it. How can you tell from the two counts that some value repeats?
4. Look at the bottom row. Which elements were read by more than one check?
5. Whatever the number of steps, which part of the array is left?
6. If a tail has a repeat, can a longer tail be free of repeats? What about a shorter one?
7. So from which side would you read, and what do you need to remember?
8. Show `keep-from-the-right`, then step through it. At position 0, why can't that 2 stay? If the array went on further left, why would no longer tail be any better?
9. How many elements stand before `start`? How many steps remove them all?
10. At the end of `keep-from-the-right`, the step also takes two green elements, which could stay. Why is that all right?
11. Show `first-repeat`, then step through it. What did this version never look at?

## Traps

- **Stopping at the first repeat from the left.** Ask: "After your last step, is there still a repeat in what is left?" Let them run `early-then-late`.
- **Rounding the division down.** Ask: "Two elements must go. How many steps is that?" Let them run `short-tail`.
- **Counting the extra copies.** Ask: "Can a step take only the extra copies, or must it take what stands in front of them?" Let them run `paired-runs`.

## Prerequisites

- Reading an array from right to left by position.
- Sets, and checking whether a value is in one.
- Whole-number division, and how to round it up.
