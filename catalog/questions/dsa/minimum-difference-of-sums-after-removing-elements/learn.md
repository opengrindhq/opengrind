## Pattern

Fix the split point, then keep the best `n` values on each side with a heap. One pass from each end gives every split its two sums.

## Key insight

Once the cut between the halves is fixed, each side chooses alone: the `n` smallest before it, the `n` largest after it. Moving the cut one place adds one value and drops one, so no side is ever sorted again.

## Questions that lead there

1. Show `question`. To make the difference small, what do you want from the left half? And from the right half?
2. Suppose I tell you where the left half ends. Which values would each side take?
3. Where can that cut go, if each side needs `n` values? How many cuts is that?
4. Show `every-cut`, then step through it. What would sorting both sides at every cut cost for 300,000 values?
5. The cut moves one place right. How many values join the left side? How many must leave?
6. Which one leaves, and could it be needed again later? Show `left-sums`, then step through it.
7. What kind of store gives you its largest value quickly?
8. Now the right side. Which end do you start from, and which value leaves? Show `right-sums`, then step through it.
9. You have both sums for every cut. What is left to do? Show `subtract`, then step through it.
10. What if the best cut is the very last one?

## Traps

- **Stopping one cut early.** The last cut is allowed: it leaves just enough values after it for the right half. Let them run `last-cut-best`. Stopping early gives -13 there, and the answer is -16.
- **Dropping from the wrong end.** The left side must lose its largest value, not its smallest. Let them run `example-4` with a left side that drops its smallest. It gives -2, and the answer is -6.
- **Saving a sum only when it changes.** When the new value leaves at once, the sum stays the same, but that cut still needs it. Let them run `example-2`, where 7 joins and leaves.
- **Adding in 32 bits.** One half can add to 10 billion. In a language with fixed-size integers, let them run `random-large`.

## Prerequisites

- A heap: adding a value, and removing the smallest or largest one.
- Running sums, updated as one value comes in and one goes out.
